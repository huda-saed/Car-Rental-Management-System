using System;
using System.Data;

namespace CarRentalManagementSystem
{
    /// <summary>Return process: late charge, damage charge, fuel charge, final invoice and deposit refund.</summary>
    public class ReturnService
    {
        public ReturnCalculation Calculate(int rentalId, DateTime returnDateTime, string fuelIn, int mileageIn, decimal damageCharge)
        {
            if (rentalId <= 0) throw new ValidationException("Please choose the rental that is being returned.", "cmbRental");
            if (string.IsNullOrEmpty(fuelIn)) throw new ValidationException("Please choose the fuel level.", "cmbFuel");
            if (damageCharge < 0) throw new ValidationException("Damage charge cannot be negative.", "numDamage");

            DataTable t = DatabaseHelper.GetTable(
                "SELECT r.RentalID, r.BookingID, r.IssueDate, r.FuelOut, r.MileageOut, r.DepositAmount, r.Status, " +
                "b.ReturnDate, b.TotalAmount, b.DailyRate, " +
                "ISNULL((SELECT SUM(Amount) FROM Payments p WHERE p.BookingID = b.BookingID AND p.PaymentType = 'Rental Payment'), 0) AS RentalPaid " +
                "FROM Rentals r INNER JOIN Bookings b ON b.BookingID = r.BookingID WHERE r.RentalID = @id",
                DatabaseHelper.P("@id", rentalId));
            if (t.Rows.Count == 0) throw new ValidationException("Rental not found.", "cmbRental");
            DataRow r = t.Rows[0];

            if (Convert.ToString(r["Status"]) != "Active")
                throw new ValidationException("This rental is already closed.", "cmbRental");
            if (returnDateTime < Convert.ToDateTime(r["IssueDate"]))
                throw new ValidationException("The return date cannot be before the issue date.", "dtpReturnDate");
            if (mileageIn < Convert.ToInt32(r["MileageOut"]))
                throw new ValidationException("Mileage in cannot be less than mileage out (" + Convert.ToInt32(r["MileageOut"]) + " km).", "numMileageIn");

            SettingsRepository s = new SettingsRepository();
            decimal lateMult = s.GetNumber("LateFeeMultiplier", 1.5m);
            decimal perQuarter = s.GetNumber("FuelChargePerQuarter", 5m);

            ReturnCalculation c = new ReturnCalculation();
            c.RentalId = rentalId;
            c.BookingId = Convert.ToInt32(r["BookingID"]);
            c.DailyRate = Convert.ToDecimal(r["DailyRate"]);
            c.PlannedReturn = Convert.ToDateTime(r["ReturnDate"]);
            c.ActualReturn = returnDateTime;
            c.LateDays = Math.Max(0, (returnDateTime.Date - c.PlannedReturn.Date).Days);
            c.LateCharge = Math.Round(c.LateDays * c.DailyRate * lateMult, 2);
            c.DamageCharge = damageCharge;

            int quartersMissing = Math.Max(0, Array.IndexOf(RentalService.FuelLevels, Convert.ToString(r["FuelOut"])) -
                                              Array.IndexOf(RentalService.FuelLevels, fuelIn));
            c.FuelCharge = quartersMissing * perQuarter;

            c.RentalTotal = Convert.ToDecimal(r["TotalAmount"]);
            c.RentalPaid = Convert.ToDecimal(r["RentalPaid"]);
            c.RentalBalance = Math.Max(0, c.RentalTotal - c.RentalPaid);
            c.Deposit = Convert.ToDecimal(r["DepositAmount"]);

            c.TotalDue = c.RentalBalance + c.LateCharge + c.DamageCharge + c.FuelCharge;
            c.DepositApplied = Math.Min(c.Deposit, c.TotalDue);
            c.DepositRefund = c.Deposit - c.DepositApplied;
            c.AmountToCollect = c.TotalDue - c.DepositApplied;
            return c;
        }

        public int Complete(int rentalId, DateTime returnDateTime, string fuelIn, int mileageIn, decimal damageCharge,
                            string damageNotes, string method, bool refundNow)
        {
            ReturnCalculation c = Calculate(rentalId, returnDateTime, fuelIn, mileageIn, damageCharge);
            if (c.DamageCharge > 0 && string.IsNullOrWhiteSpace(damageNotes))
                throw new ValidationException("Please describe the damage.", "txtDamageNotes");

            using (UnitOfWork tx = new UnitOfWork())
            {
                int returnId = tx.Insert(
                    "INSERT INTO Returns (RentalID, ReturnDate, FuelIn, MileageIn, LateDays, LateCharge, DamageCharge, DamageNotes, FuelCharge, " +
                    "RentalBalance, TotalDue, DepositApplied, DepositRefund, AmountCollected, ReceivedBy) " +
                    "VALUES (@r, @date, @fuel, @mil, @ld, @lc, @dc, @dn, @fc, @bal, @due, @app, @ref, @col, @by)",
                    DatabaseHelper.P("@r", rentalId), DatabaseHelper.P("@date", returnDateTime), DatabaseHelper.P("@fuel", fuelIn),
                    DatabaseHelper.P("@mil", mileageIn), DatabaseHelper.P("@ld", c.LateDays), DatabaseHelper.P("@lc", c.LateCharge),
                    DatabaseHelper.P("@dc", c.DamageCharge),
                    DatabaseHelper.P("@dn", string.IsNullOrWhiteSpace(damageNotes) ? null : damageNotes.Trim()),
                    DatabaseHelper.P("@fc", c.FuelCharge), DatabaseHelper.P("@bal", c.RentalBalance), DatabaseHelper.P("@due", c.TotalDue),
                    DatabaseHelper.P("@app", c.DepositApplied), DatabaseHelper.P("@ref", c.DepositRefund),
                    DatabaseHelper.P("@col", c.AmountToCollect), DatabaseHelper.P("@by", Session.UserId));

                if (c.DepositApplied > 0)
                    RentalService.AddPayment(tx, c.BookingId, rentalId, "Deposit Applied", c.DepositApplied, "Deposit", "Charges taken from the deposit");
                if (c.AmountToCollect > 0)
                    RentalService.AddPayment(tx, c.BookingId, rentalId, "Final Settlement", c.AmountToCollect, method, "Collected at return");
                if (refundNow && c.DepositRefund > 0)
                    RentalService.AddPayment(tx, c.BookingId, rentalId, "Deposit Refund", c.DepositRefund, method, "Deposit returned to customer");

                tx.Execute("UPDATE Rentals SET Status = 'Closed' WHERE RentalID = @r", DatabaseHelper.P("@r", rentalId));
                tx.Execute("UPDATE Bookings SET Status = 'Completed' WHERE BookingID = @b", DatabaseHelper.P("@b", c.BookingId));
                tx.Execute("UPDATE Cars SET Status = 'Available', Mileage = @mil WHERE CarID = (SELECT CarID FROM Bookings WHERE BookingID = @b)",
                           DatabaseHelper.P("@mil", mileageIn), DatabaseHelper.P("@b", c.BookingId));
                tx.Commit();
                AuditService.Log("Return", "Processed return #" + returnId + " for rental #" + rentalId);
                return returnId;
            }
        }
    }
}

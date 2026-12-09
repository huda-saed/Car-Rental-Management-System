using System;
using System.Data;

namespace CarRentalManagementSystem
{
    public class IssueRequest
    {
        public int BookingId { get; set; }
        public string FuelOut { get; set; }
        public int MileageOut { get; set; }
        public decimal Deposit { get; set; }
        public string DepositMethod { get; set; }
        public decimal AdvancePayment { get; set; }
        public string AdvanceMethod { get; set; }
    }

    /// <summary>Issues a car to a customer (rental agreement). Everything happens in ONE transaction.</summary>
    public class RentalService
    {
        public static readonly string[] FuelLevels = { "Empty", "1/4", "1/2", "3/4", "Full" };

        public int Issue(IssueRequest q)
        {
            if (q.BookingId <= 0) throw new ValidationException("Please choose a booking.", "cmbBooking");
            if (string.IsNullOrEmpty(q.FuelOut)) throw new ValidationException("Please choose the fuel level.", "cmbFuel");
            if (q.Deposit < 0) throw new ValidationException("Deposit cannot be negative.", "numDeposit");
            if (q.AdvancePayment < 0) throw new ValidationException("Payment cannot be negative.", "numAdvance");

            using (UnitOfWork tx = new UnitOfWork())
            {
                DataTable t = tx.GetTable(
                    "SELECT b.Status, b.PickupDate, b.ReturnDate, b.TotalAmount, b.CustomerID, b.CarID, c.IsBlacklisted, c.LicenceExpiry, " +
                    "ca.Status AS CarStatus, ca.Mileage " +
                    "FROM Bookings b INNER JOIN Customers c ON c.CustomerID = b.CustomerID INNER JOIN Cars ca ON ca.CarID = b.CarID " +
                    "WHERE b.BookingID = @id", DatabaseHelper.P("@id", q.BookingId));
                if (t.Rows.Count == 0) throw new ValidationException("Booking not found.", "cmbBooking");
                DataRow r = t.Rows[0];

                string status = Convert.ToString(r["Status"]);
                if (status != "Pending" && status != "Confirmed")
                    throw new ValidationException("This booking is " + status + " and cannot be issued.", "cmbBooking");
                if (Convert.ToBoolean(r["IsBlacklisted"]))
                    throw new ValidationException("This customer is blacklisted. The car cannot be issued.", "cmbBooking");
                DateTime ret = Convert.ToDateTime(r["ReturnDate"]);
                if (Convert.ToDateTime(r["LicenceExpiry"]).Date < DateTime.Today || Convert.ToDateTime(r["LicenceExpiry"]).Date < ret.Date)
                    throw new ValidationException("The customer's driving licence is expired or will expire before the return date.", "cmbBooking");
                if (Convert.ToDateTime(r["PickupDate"]).Date > DateTime.Today.AddDays(2))
                    throw new ValidationException("This booking starts on " + Convert.ToDateTime(r["PickupDate"]).ToString("yyyy-MM-dd") +
                                                  ". A car can be issued only 2 days before the pick-up date.", "cmbBooking");
                if (ret.Date < DateTime.Today)
                    throw new ValidationException("The return date of this booking has already passed. Edit the booking first.", "cmbBooking");
                if (Convert.ToString(r["CarStatus"]) != Car.Available)
                    throw new ValidationException("The car is not available right now (status: " + Convert.ToString(r["CarStatus"]) + ").", "cmbBooking");
                if (q.MileageOut < Convert.ToInt32(r["Mileage"]))
                    throw new ValidationException("Mileage cannot be less than the car's current mileage (" + Convert.ToInt32(r["Mileage"]) + " km).", "numMileage");

                decimal total = Convert.ToDecimal(r["TotalAmount"]);
                if (q.AdvancePayment > total)
                    throw new ValidationException("The payment cannot be more than the rental total (" + total.ToString("N2") + ").", "numAdvance");

                int rentalId = tx.Insert(
                    "INSERT INTO Rentals (BookingID, IssueDate, FuelOut, MileageOut, DepositAmount, IssuedBy, Status) " +
                    "VALUES (@b, GETDATE(), @fuel, @mil, @dep, @by, 'Active')",
                    DatabaseHelper.P("@b", q.BookingId), DatabaseHelper.P("@fuel", q.FuelOut), DatabaseHelper.P("@mil", q.MileageOut),
                    DatabaseHelper.P("@dep", q.Deposit), DatabaseHelper.P("@by", Session.UserId));

                tx.Execute("UPDATE Bookings SET Status = 'Issued' WHERE BookingID = @b", DatabaseHelper.P("@b", q.BookingId));
                tx.Execute("UPDATE Cars SET Status = 'Rented', Mileage = @mil WHERE CarID = @c",
                           DatabaseHelper.P("@mil", q.MileageOut), DatabaseHelper.P("@c", Convert.ToInt32(r["CarID"])));

                if (q.Deposit > 0) AddPayment(tx, q.BookingId, rentalId, "Deposit", q.Deposit, q.DepositMethod, "Deposit at pick-up");
                if (q.AdvancePayment > 0) AddPayment(tx, q.BookingId, rentalId, "Rental Payment", q.AdvancePayment, q.AdvanceMethod, "Payment at pick-up");

                tx.Commit();
                AuditService.Log("Rental", "Issued car for booking #" + q.BookingId + " (rental #" + rentalId + ")");
                return rentalId;
            }
        }

        internal static void AddPayment(UnitOfWork tx, int bookingId, int rentalId, string type, decimal amount, string method, string notes)
        {
            tx.Execute(
                "INSERT INTO Payments (BookingID, RentalID, PaymentType, Amount, Method, PaymentDate, ReceivedBy, Notes) " +
                "VALUES (@b, @r, @t, @a, @m, GETDATE(), @u, @n)",
                DatabaseHelper.P("@b", bookingId), DatabaseHelper.P("@r", rentalId), DatabaseHelper.P("@t", type),
                DatabaseHelper.P("@a", amount), DatabaseHelper.P("@m", string.IsNullOrEmpty(method) ? "Cash" : method),
                DatabaseHelper.P("@u", Session.UserId), DatabaseHelper.P("@n", notes));
        }
    }
}

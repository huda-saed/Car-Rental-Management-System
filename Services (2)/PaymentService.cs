using System;
using System.Data;

namespace CarRentalManagementSystem
{
    public class PaymentService
    {
        public static readonly string[] Methods = { "Cash", "Card", "Mobile Money", "Bank Transfer" };
        private readonly PaymentRepository _payments = new PaymentRepository();

        public int Record(int bookingId, string type, decimal amount, string method, string notes)
        {
            if (bookingId <= 0) throw new ValidationException("Please choose a booking.", "cmbBooking");
            if (amount <= 0) throw new ValidationException("Amount must be greater than 0.", "numAmount");
            if (string.IsNullOrEmpty(method)) throw new ValidationException("Please choose a payment method.", "cmbMethod");

            DataRow info = _payments.BookingBalance(bookingId);
            if (info == null) throw new ValidationException("Booking not found.", "cmbBooking");
            decimal balance = Convert.ToDecimal(info["TotalAmount"]) - Convert.ToDecimal(info["Paid"]);
            int? rentalId = info["RentalID"] == DBNull.Value ? (int?)null : Convert.ToInt32(info["RentalID"]);

            if (type == "Rental Payment")
            {
                if (amount > balance)
                    throw new ValidationException("The amount is more than the unpaid balance (" + balance.ToString("N2") + ").", "numAmount");
            }
            else if (type == "Deposit")
            {
                if (rentalId == null || Convert.ToString(info["RentalStatus"]) != "Active")
                    throw new ValidationException("A deposit can be taken only for a car that is currently issued (active rental).", "cmbType");
            }
            else throw new ValidationException("Choose the payment type.", "cmbType");

            int id = _payments.Insert(bookingId, rentalId, type, amount, method, notes);
            if (type == "Deposit")
                DatabaseHelper.Execute("UPDATE Rentals SET DepositAmount = DepositAmount + @a WHERE RentalID = @r",
                                       DatabaseHelper.P("@a", amount), DatabaseHelper.P("@r", rentalId.Value));
            AuditService.Log("Payment", type + " of " + amount.ToString("N2") + " for booking #" + bookingId);
            return id;
        }

        /// <summary>Refunds the deposit that is still held for a CLOSED rental.</summary>
        public decimal RefundDeposit(int rentalId, string method)
        {
            DataTable t = DatabaseHelper.GetTable(
                "SELECT r.BookingID, r.Status FROM Rentals r WHERE r.RentalID = @id", DatabaseHelper.P("@id", rentalId));
            if (t.Rows.Count == 0) throw new ValidationException("This payment is not linked to a rental.");
            if (Convert.ToString(t.Rows[0]["Status"]) != "Closed")
                throw new ValidationException("The deposit can be refunded only after the car has been returned.");
            decimal held = _payments.DepositHeld(rentalId);
            if (held <= 0) throw new ValidationException("There is no deposit left to refund for this rental.");
            _payments.Insert(Convert.ToInt32(t.Rows[0]["BookingID"]), rentalId, "Deposit Refund", held, method, "Deposit refunded");
            AuditService.Log("Payment", "Refunded deposit " + held.ToString("N2") + " for rental #" + rentalId);
            return held;
        }

        public void Delete(int paymentId)
        {
            string type = _payments.GetPaymentType(paymentId);
            if (type != "Rental Payment")
                throw new ValidationException("Only 'Rental Payment' entries can be deleted (to correct a mistake). Deposits and refunds are part of the accounting record.");
            _payments.Delete(paymentId);
            AuditService.Log("Payment", "Deleted payment #" + paymentId);
        }
    }
}

using System;
using System.Data;

namespace CarRentalManagementSystem
{
    public class PaymentRepository : BaseRepository
    {
        public const string ReceiptNoSql = "'RCP-' + RIGHT('000000' + CAST(p.PaymentID AS VARCHAR(10)), 6)";

        public DataTable Search(string text)
        {
            return Query(
                "SELECT p.PaymentID, p.RentalID, p.BookingID, " + ReceiptNoSql + " AS [Receipt No], CONVERT(VARCHAR(16), p.PaymentDate, 120) AS [Date], " +
                "c.FullName AS [Customer], " + BookingRepository.BookingNoSql.Replace("b.", "p.") + " AS [Booking], " +
                "p.PaymentType AS [Type], p.Amount, p.Method, u.FullName AS [Received By] " +
                "FROM Payments p INNER JOIN Bookings b ON b.BookingID = p.BookingID INNER JOIN Customers c ON c.CustomerID = b.CustomerID " +
                "INNER JOIN Users u ON u.UserID = p.ReceivedBy " +
                "WHERE (@s = '' OR c.FullName LIKE '%' + @s + '%' OR p.PaymentType LIKE '%' + @s + '%' OR p.Method LIKE '%' + @s + '%' " +
                "OR " + ReceiptNoSql + " LIKE '%' + @s + '%') ORDER BY p.PaymentID DESC", P("@s", text ?? ""));
        }

        /// <summary>Bookings that can receive a payment (not cancelled).</summary>
        public DataTable BookingsForCombo()
        {
            return Query(
                "SELECT b.BookingID, " + BookingRepository.BookingNoSql + " + '  |  ' + c.FullName + '  |  ' + ca.PlateNumber + '  |  ' + b.Status AS Display " +
                "FROM Bookings b INNER JOIN Customers c ON c.CustomerID = b.CustomerID INNER JOIN Cars ca ON ca.CarID = b.CarID " +
                "WHERE b.Status <> 'Cancelled' ORDER BY b.BookingID DESC");
        }

        public DataRow BookingBalance(int bookingId)
        {
            DataTable t = Query(
                "SELECT b.TotalAmount, b.Status, " +
                "ISNULL((SELECT SUM(Amount) FROM Payments WHERE BookingID = b.BookingID AND PaymentType = 'Rental Payment'), 0) AS Paid, " +
                "(SELECT TOP 1 RentalID FROM Rentals WHERE BookingID = b.BookingID) AS RentalID, " +
                "(SELECT TOP 1 Status FROM Rentals WHERE BookingID = b.BookingID) AS RentalStatus " +
                "FROM Bookings b WHERE b.BookingID = @id", P("@id", bookingId));
            return t.Rows.Count == 0 ? null : t.Rows[0];
        }

        public int Insert(int bookingId, int? rentalId, string type, decimal amount, string method, string notes)
        {
            return DatabaseHelper.Insert(
                "INSERT INTO Payments (BookingID, RentalID, PaymentType, Amount, Method, PaymentDate, ReceivedBy, Notes) " +
                "VALUES (@b, @r, @type, @amt, @method, GETDATE(), @by, @notes)",
                P("@b", bookingId), P("@r", rentalId), P("@type", type), P("@amt", amount), P("@method", method),
                P("@by", Session.UserId), P("@notes", string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()));
        }

        /// <summary>Deposit that the company still holds for a rental (paid - applied - refunded).</summary>
        public decimal DepositHeld(int rentalId)
        {
            object v = Scalar(
                "SELECT r.DepositAmount - ISNULL((SELECT SUM(Amount) FROM Payments WHERE RentalID = r.RentalID AND PaymentType IN ('Deposit Applied', 'Deposit Refund')), 0) " +
                "FROM Rentals r WHERE r.RentalID = @id", P("@id", rentalId));
            return v == null || v == DBNull.Value ? 0m : Convert.ToDecimal(v);
        }

        public DataRow ReceiptDetails(int paymentId)
        {
            DataTable t = Query(
                "SELECT p.PaymentID, " + ReceiptNoSql + " AS ReceiptNo, p.PaymentDate, p.PaymentType, p.Amount, p.Method, p.Notes, " +
                "c.FullName, c.Phone, ca.PlateNumber, ca.Make + ' ' + ca.Model AS CarName, b.BookingID, b.TotalAmount, u.FullName AS ReceivedByName, " +
                "ISNULL((SELECT SUM(Amount) FROM Payments WHERE BookingID = b.BookingID AND PaymentType = 'Rental Payment'), 0) AS RentalPaid " +
                "FROM Payments p INNER JOIN Bookings b ON b.BookingID = p.BookingID INNER JOIN Customers c ON c.CustomerID = b.CustomerID " +
                "INNER JOIN Cars ca ON ca.CarID = b.CarID INNER JOIN Users u ON u.UserID = p.ReceivedBy WHERE p.PaymentID = @id",
                P("@id", paymentId));
            return t.Rows.Count == 0 ? null : t.Rows[0];
        }

        public string GetPaymentType(int paymentId)
        {
            return S(Scalar("SELECT PaymentType FROM Payments WHERE PaymentID = @id", P("@id", paymentId)));
        }

        public void Delete(int paymentId)
        {
            Execute("DELETE FROM Payments WHERE PaymentID = @id", P("@id", paymentId));
        }
    }
}

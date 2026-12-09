using System;
using System.Data;

namespace CarRentalManagementSystem
{
    public class ReturnRepository : BaseRepository
    {
        public const string InvoiceNoSql = "'INV-' + RIGHT('0000' + CAST(rt.ReturnID AS VARCHAR(10)), 4)";

        public DataTable Search(string text)
        {
            return Query(
                "SELECT rt.ReturnID, " + InvoiceNoSql + " AS [Invoice No], c.FullName AS [Customer], " +
                "ca.PlateNumber + ' - ' + ca.Make + ' ' + ca.Model AS [Car], CONVERT(VARCHAR(16), rt.ReturnDate, 120) AS [Returned], " +
                "rt.LateDays AS [Late Days], rt.LateCharge AS [Late Charge], rt.DamageCharge AS [Damage], rt.FuelCharge AS [Fuel], " +
                "rt.TotalDue AS [Total Due], rt.DepositRefund AS [Deposit Refund] " +
                "FROM Returns rt INNER JOIN Rentals r ON r.RentalID = rt.RentalID INNER JOIN Bookings b ON b.BookingID = r.BookingID " +
                "INNER JOIN Customers c ON c.CustomerID = b.CustomerID INNER JOIN Cars ca ON ca.CarID = b.CarID " +
                "WHERE (@s = '' OR c.FullName LIKE '%' + @s + '%' OR ca.PlateNumber LIKE '%' + @s + '%' OR " + InvoiceNoSql + " LIKE '%' + @s + '%') " +
                "ORDER BY rt.ReturnID DESC", P("@s", text ?? ""));
        }

        /// <summary>All data of the final invoice of one return.</summary>
        public DataRow InvoiceDetails(int returnId)
        {
            DataTable t = Query(
                "SELECT rt.ReturnID, " + InvoiceNoSql + " AS InvoiceNo, rt.ReturnDate, rt.FuelIn, rt.MileageIn, rt.LateDays, rt.LateCharge, " +
                "rt.DamageCharge, rt.DamageNotes, rt.FuelCharge, rt.RentalBalance, rt.TotalDue, rt.DepositApplied, rt.DepositRefund, rt.AmountCollected, " +
                "r.RentalID, " + RentalRepository.ContractNoSql + " AS ContractNo, r.IssueDate, r.FuelOut, r.MileageOut, r.DepositAmount, " +
                "b.PickupDate, b.ReturnDate AS PlannedReturn, b.TotalDays, b.DailyRate, b.TotalAmount, " +
                "c.FullName, c.Phone, ca.PlateNumber, ca.Make + ' ' + ca.Model AS CarName, u.FullName AS ReceivedByName, " +
                "ISNULL((SELECT SUM(Amount) FROM Payments p WHERE p.BookingID = b.BookingID AND p.PaymentType = 'Rental Payment'), 0) AS RentalPaid " +
                "FROM Returns rt INNER JOIN Rentals r ON r.RentalID = rt.RentalID INNER JOIN Bookings b ON b.BookingID = r.BookingID " +
                "INNER JOIN Customers c ON c.CustomerID = b.CustomerID INNER JOIN Cars ca ON ca.CarID = b.CarID " +
                "INNER JOIN Users u ON u.UserID = rt.ReceivedBy WHERE rt.ReturnID = @id", P("@id", returnId));
            return t.Rows.Count == 0 ? null : t.Rows[0];
        }
    }
}

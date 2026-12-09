using System;
using System.Data;

namespace CarRentalManagementSystem
{
    public class RentalRepository : BaseRepository
    {
        public const string ContractNoSql = "'CNT-' + RIGHT('0000' + CAST(r.RentalID AS VARCHAR(10)), 4)";

        public DataTable Search(string text)
        {
            return Query(
                "SELECT r.RentalID, " + ContractNoSql + " AS [Contract No], c.FullName AS [Customer], " +
                "ca.PlateNumber + ' - ' + ca.Make + ' ' + ca.Model AS [Car], " +
                "CONVERT(VARCHAR(16), r.IssueDate, 120) AS [Issued], CONVERT(VARCHAR(10), b.ReturnDate, 23) AS [Due Back], " +
                "r.FuelOut AS [Fuel Out], r.MileageOut AS [Mileage Out], r.DepositAmount AS [Deposit], " +
                "CASE WHEN r.Status = 'Active' AND b.ReturnDate < CAST(GETDATE() AS DATE) THEN 'Overdue' ELSE r.Status END AS [Status] " +
                "FROM Rentals r INNER JOIN Bookings b ON b.BookingID = r.BookingID " +
                "INNER JOIN Customers c ON c.CustomerID = b.CustomerID INNER JOIN Cars ca ON ca.CarID = b.CarID " +
                "WHERE (@s = '' OR c.FullName LIKE '%' + @s + '%' OR ca.PlateNumber LIKE '%' + @s + '%' " +
                "OR ca.Make LIKE '%' + @s + '%' OR r.Status LIKE '%' + @s + '%' OR " + ContractNoSql + " LIKE '%' + @s + '%') " +
                "ORDER BY r.RentalID DESC", P("@s", text ?? ""));
        }

        /// <summary>Bookings that are ready to be handed over to the customer.</summary>
        public DataTable IssuableBookings()
        {
            return Query(
                "SELECT b.BookingID, " + BookingRepository.BookingNoSql + " + '  |  ' + c.FullName + '  |  ' + ca.PlateNumber + ' ' + ca.Make + ' ' + ca.Model + " +
                "'  |  ' + CONVERT(VARCHAR(10), b.PickupDate, 23) + ' to ' + CONVERT(VARCHAR(10), b.ReturnDate, 23) AS Display " +
                "FROM Bookings b INNER JOIN Customers c ON c.CustomerID = b.CustomerID INNER JOIN Cars ca ON ca.CarID = b.CarID " +
                "WHERE b.Status IN ('Pending', 'Confirmed') AND b.PickupDate <= DATEADD(DAY, 2, CAST(GETDATE() AS DATE)) " +
                "ORDER BY b.PickupDate, b.BookingID");
        }

        /// <summary>Everything the agent needs to see before handing the car over.</summary>
        public DataRow BookingInfo(int bookingId)
        {
            DataTable t = Query(
                "SELECT b.BookingID, b.Status AS BookingStatus, b.PickupDate, b.ReturnDate, b.TotalDays, b.DailyRate, b.TotalAmount, " +
                "c.FullName, c.Phone, c.LicenceNumber, c.LicenceExpiry, c.IsBlacklisted, " +
                "ca.CarID, ca.PlateNumber, ca.Make + ' ' + ca.Model AS CarName, ca.Mileage, ca.Status AS CarStatus, cat.DefaultDeposit, " +
                "ISNULL((SELECT SUM(Amount) FROM Payments p WHERE p.BookingID = b.BookingID AND p.PaymentType = 'Rental Payment'), 0) AS Paid " +
                "FROM Bookings b INNER JOIN Customers c ON c.CustomerID = b.CustomerID " +
                "INNER JOIN Cars ca ON ca.CarID = b.CarID INNER JOIN CarCategories cat ON cat.CategoryID = ca.CategoryID " +
                "WHERE b.BookingID = @id", P("@id", bookingId));
            return t.Rows.Count == 0 ? null : t.Rows[0];
        }

        /// <summary>Full details of one rental (used to print the rental contract).</summary>
        public DataRow Details(int rentalId)
        {
            DataTable t = Query(
                "SELECT r.RentalID, " + ContractNoSql + " AS ContractNo, r.IssueDate, r.FuelOut, r.MileageOut, r.DepositAmount, r.Status, " +
                "b.BookingID, b.PickupDate, b.ReturnDate, b.TotalDays, b.DailyRate, b.TotalAmount, " +
                "c.FullName, c.Phone, c.Address, c.IDNumber, c.LicenceNumber, c.LicenceExpiry, " +
                "ca.PlateNumber, ca.Make + ' ' + ca.Model + ' (' + CAST(ca.[Year] AS VARCHAR(4)) + ')' AS CarName, cat.CategoryName, " +
                "u.FullName AS IssuedByName, " +
                "ISNULL((SELECT SUM(Amount) FROM Payments p WHERE p.BookingID = b.BookingID AND p.PaymentType = 'Rental Payment'), 0) AS Paid " +
                "FROM Rentals r INNER JOIN Bookings b ON b.BookingID = r.BookingID " +
                "INNER JOIN Customers c ON c.CustomerID = b.CustomerID INNER JOIN Cars ca ON ca.CarID = b.CarID " +
                "INNER JOIN CarCategories cat ON cat.CategoryID = ca.CategoryID INNER JOIN Users u ON u.UserID = r.IssuedBy " +
                "WHERE r.RentalID = @id", P("@id", rentalId));
            return t.Rows.Count == 0 ? null : t.Rows[0];
        }

        /// <summary>Rentals that are still out (used by the Returns screen).</summary>
        public DataTable ActiveRentalsForCombo()
        {
            return Query(
                "SELECT r.RentalID, " + ContractNoSql + " + '  |  ' + c.FullName + '  |  ' + ca.PlateNumber + ' ' + ca.Make + ' ' + ca.Model + " +
                "'  |  due ' + CONVERT(VARCHAR(10), b.ReturnDate, 23) AS Display " +
                "FROM Rentals r INNER JOIN Bookings b ON b.BookingID = r.BookingID " +
                "INNER JOIN Customers c ON c.CustomerID = b.CustomerID INNER JOIN Cars ca ON ca.CarID = b.CarID " +
                "WHERE r.Status = 'Active' ORDER BY b.ReturnDate");
        }
    }
}

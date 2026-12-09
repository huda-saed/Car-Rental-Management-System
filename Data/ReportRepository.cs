using System;
using System.Data;

namespace CarRentalManagementSystem
{
    /// <summary>All queries behind the printable reports.</summary>
    public class ReportRepository : BaseRepository
    {
        private const string RevenueTypes = "('Rental Payment', 'Deposit Applied', 'Final Settlement')";

        public DataTable AvailableCars()
        {
            return Query(
                "SELECT c.PlateNumber AS [Plate Number], cat.CategoryName AS [Category], c.Make, c.Model, c.[Year], " +
                "c.DailyRate AS [Daily Rate], c.Mileage, c.Status " +
                "FROM Cars c INNER JOIN CarCategories cat ON cat.CategoryID = c.CategoryID " +
                "WHERE c.Status = 'Available' ORDER BY cat.CategoryName, c.DailyRate");
        }

        public DataTable ActiveRentals()
        {
            return Query(
                "SELECT " + RentalRepository.ContractNoSql + " AS [Contract No], c.FullName AS [Customer], c.Phone, " +
                "ca.PlateNumber + ' ' + ca.Make + ' ' + ca.Model AS [Car], CONVERT(VARCHAR(10), r.IssueDate, 23) AS [Issued], " +
                "CONVERT(VARCHAR(10), b.ReturnDate, 23) AS [Due Back], r.DepositAmount AS [Deposit], " +
                "CASE WHEN b.ReturnDate < CAST(GETDATE() AS DATE) THEN 'Overdue' ELSE 'Active' END AS [Status] " +
                "FROM Rentals r INNER JOIN Bookings b ON b.BookingID = r.BookingID INNER JOIN Customers c ON c.CustomerID = b.CustomerID " +
                "INNER JOIN Cars ca ON ca.CarID = b.CarID WHERE r.Status = 'Active' ORDER BY b.ReturnDate");
        }

        public DataTable RevenuePerCar(DateTime from, DateTime to)
        {
            return Query(
                "SELECT c.PlateNumber AS [Plate Number], c.Make + ' ' + c.Model AS [Car], cat.CategoryName AS [Category], " +
                "COUNT(DISTINCT p.BookingID) AS [Rentals], ISNULL(SUM(p.Amount), 0) AS [Revenue] " +
                "FROM Cars c INNER JOIN CarCategories cat ON cat.CategoryID = c.CategoryID " +
                "LEFT JOIN Bookings b ON b.CarID = c.CarID " +
                "LEFT JOIN Payments p ON p.BookingID = b.BookingID AND p.PaymentType IN " + RevenueTypes +
                " AND p.PaymentDate >= @from AND p.PaymentDate < DATEADD(DAY, 1, @to) " +
                "GROUP BY c.PlateNumber, c.Make, c.Model, cat.CategoryName ORDER BY ISNULL(SUM(p.Amount), 0) DESC",
                P("@from", from.Date), P("@to", to.Date));
        }

        public DataTable MonthlyRevenue(DateTime from, DateTime to)
        {
            return Query(
                "SELECT CONVERT(VARCHAR(7), p.PaymentDate, 120) AS [Month], COUNT(*) AS [Payments], SUM(p.Amount) AS [Revenue] " +
                "FROM Payments p WHERE p.PaymentType IN " + RevenueTypes +
                " AND p.PaymentDate >= @from AND p.PaymentDate < DATEADD(DAY, 1, @to) " +
                "GROUP BY CONVERT(VARCHAR(7), p.PaymentDate, 120) ORDER BY [Month]",
                P("@from", from.Date), P("@to", to.Date));
        }

        public DataTable OverdueReturns()
        {
            decimal mult = new SettingsRepository().GetNumber("LateFeeMultiplier", 1.5m);
            return Query(
                "SELECT " + RentalRepository.ContractNoSql + " AS [Contract No], c.FullName AS [Customer], c.Phone, " +
                "ca.PlateNumber + ' ' + ca.Make + ' ' + ca.Model AS [Car], CONVERT(VARCHAR(10), b.ReturnDate, 23) AS [Due Back], " +
                "DATEDIFF(DAY, b.ReturnDate, CAST(GETDATE() AS DATE)) AS [Days Overdue], " +
                "DATEDIFF(DAY, b.ReturnDate, CAST(GETDATE() AS DATE)) * b.DailyRate * @m AS [Late Charge So Far] " +
                "FROM Rentals r INNER JOIN Bookings b ON b.BookingID = r.BookingID INNER JOIN Customers c ON c.CustomerID = b.CustomerID " +
                "INNER JOIN Cars ca ON ca.CarID = b.CarID WHERE r.Status = 'Active' AND b.ReturnDate < CAST(GETDATE() AS DATE) " +
                "ORDER BY b.ReturnDate", P("@m", mult));
        }

        public DataTable CustomerHistory(int customerId)
        {
            return Query(
                "SELECT " + BookingRepository.BookingNoSql + " AS [Booking No], ca.PlateNumber + ' ' + ca.Make + ' ' + ca.Model AS [Car], " +
                "CONVERT(VARCHAR(10), b.PickupDate, 23) AS [Pick-up], CONVERT(VARCHAR(10), b.ReturnDate, 23) AS [Return], " +
                "b.TotalDays AS [Days], b.TotalAmount AS [Total], " +
                "ISNULL((SELECT SUM(Amount) FROM Payments WHERE BookingID = b.BookingID AND PaymentType = 'Rental Payment'), 0) AS [Paid], " +
                "ISNULL((SELECT SUM(rt.LateCharge + rt.DamageCharge + rt.FuelCharge) FROM Returns rt INNER JOIN Rentals r ON r.RentalID = rt.RentalID " +
                "WHERE r.BookingID = b.BookingID), 0) AS [Extra Charges], b.Status " +
                "FROM Bookings b INNER JOIN Cars ca ON ca.CarID = b.CarID WHERE b.CustomerID = @c ORDER BY b.PickupDate DESC",
                P("@c", customerId));
        }

        public DataTable PaymentSummary(DateTime from, DateTime to)
        {
            return Query(
                "SELECT p.PaymentType AS [Type], p.Method, COUNT(*) AS [Count], SUM(p.Amount) AS [Total] FROM Payments p " +
                "WHERE p.PaymentDate >= @from AND p.PaymentDate < DATEADD(DAY, 1, @to) GROUP BY p.PaymentType, p.Method ORDER BY p.PaymentType, p.Method",
                P("@from", from.Date), P("@to", to.Date));
        }
    }
}

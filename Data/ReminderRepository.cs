using System;
using System.Data;

namespace CarRentalManagementSystem
{
    /// <summary>Finds everything that needs attention: insurance/maintenance expiry, overdue cars, licences.</summary>
    public class ReminderRepository : BaseRepository
    {
        public DataTable GetReminders()
        {
            SettingsRepository s = new SettingsRepository();
            int insDays = (int)s.GetNumber("InsuranceReminderDays", 30);
            int mntDays = (int)s.GetNumber("MaintenanceReminderDays", 14);

            string today = "CAST(GETDATE() AS DATE)";
            string sql =
                "SELECT CAST(N'Insurance' AS NVARCHAR(30)) AS [Type], CAST(ca.PlateNumber + ' ' + ca.Make + ' ' + ca.Model AS NVARCHAR(120)) AS [Item], " +
                "CAST(i.Provider + ' policy ' + i.PolicyNumber AS NVARCHAR(200)) AS [Details], i.ExpiryDate AS [Due Date], " +
                "DATEDIFF(DAY, " + today + ", i.ExpiryDate) AS [Days Left] " +
                "FROM Insurance i INNER JOIN Cars ca ON ca.CarID = i.CarID " +
                "WHERE i.ExpiryDate <= DATEADD(DAY, @ins, " + today + ") AND i.InsuranceID = " +
                "(SELECT TOP 1 i2.InsuranceID FROM Insurance i2 WHERE i2.CarID = i.CarID ORDER BY i2.ExpiryDate DESC) " +

                "UNION ALL SELECT N'Maintenance', ca.PlateNumber + ' ' + ca.Make + ' ' + ca.Model, " +
                "N'Next ' + m.ServiceType + N' is due', m.NextServiceDate, DATEDIFF(DAY, " + today + ", m.NextServiceDate) " +
                "FROM Maintenance m INNER JOIN Cars ca ON ca.CarID = m.CarID " +
                "WHERE m.Status = 'Completed' AND m.NextServiceDate IS NOT NULL AND m.NextServiceDate <= DATEADD(DAY, @mnt, " + today + ") " +
                "AND m.MaintenanceID = (SELECT TOP 1 m2.MaintenanceID FROM Maintenance m2 WHERE m2.CarID = m.CarID AND m2.Status = 'Completed' " +
                "ORDER BY m2.ServiceDate DESC, m2.MaintenanceID DESC) " +

                "UNION ALL SELECT N'Maintenance', ca.PlateNumber + ' ' + ca.Make + ' ' + ca.Model, " +
                "N'Scheduled: ' + m.ServiceType, m.ServiceDate, DATEDIFF(DAY, " + today + ", m.ServiceDate) " +
                "FROM Maintenance m INNER JOIN Cars ca ON ca.CarID = m.CarID " +
                "WHERE m.Status = 'Scheduled' AND m.ServiceDate <= DATEADD(DAY, @mnt, " + today + ") " +

                "UNION ALL SELECT N'Overdue Return', ca.PlateNumber + ' ' + ca.Make + ' ' + ca.Model, " +
                "c.FullName + N' (' + c.Phone + N') has not returned the car', b.ReturnDate, DATEDIFF(DAY, " + today + ", b.ReturnDate) " +
                "FROM Rentals r INNER JOIN Bookings b ON b.BookingID = r.BookingID INNER JOIN Customers c ON c.CustomerID = b.CustomerID " +
                "INNER JOIN Cars ca ON ca.CarID = b.CarID WHERE r.Status = 'Active' AND b.ReturnDate < " + today + " " +

                "UNION ALL SELECT N'Driving Licence', c.FullName, N'Licence ' + c.LicenceNumber + N' of customer', c.LicenceExpiry, " +
                "DATEDIFF(DAY, " + today + ", c.LicenceExpiry) FROM Customers c " +
                "WHERE c.LicenceExpiry <= DATEADD(DAY, 30, " + today + ") AND c.IsBlacklisted = 0 " +
                "ORDER BY [Days Left]";
            return Query(sql, P("@ins", insDays), P("@mnt", mntDays));
        }
    }
}

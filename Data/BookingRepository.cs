using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CarRentalManagementSystem
{
    public class BookingRepository : BaseRepository
    {
        public const string BookingNoSql = "'BK-' + RIGHT('0000' + CAST(b.BookingID AS VARCHAR(10)), 4)";

        public DataTable Search(string text)
        {
            return Query(
                "SELECT b.BookingID, " + BookingNoSql + " AS [Booking No], c.FullName AS [Customer], " +
                "ca.PlateNumber + ' - ' + ca.Make + ' ' + ca.Model AS [Car], " +
                "CONVERT(VARCHAR(10), b.PickupDate, 23) AS [Pick-up], CONVERT(VARCHAR(10), b.ReturnDate, 23) AS [Return], " +
                "b.TotalDays AS [Days], b.TotalAmount AS [Total], b.Status " +
                "FROM Bookings b INNER JOIN Customers c ON c.CustomerID = b.CustomerID " +
                "INNER JOIN Cars ca ON ca.CarID = b.CarID " +
                "WHERE (@s = '' OR c.FullName LIKE '%' + @s + '%' OR ca.PlateNumber LIKE '%' + @s + '%' " +
                "OR ca.Make LIKE '%' + @s + '%' OR ca.Model LIKE '%' + @s + '%' OR b.Status LIKE '%' + @s + '%' " +
                "OR " + BookingNoSql + " LIKE '%' + @s + '%') " +
                "ORDER BY b.BookingID DESC", P("@s", text ?? ""));
        }

        public Booking GetById(int id)
        {
            DataTable t = Query("SELECT * FROM Bookings WHERE BookingID = @id", P("@id", id));
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            return new Booking
            {
                BookingId = Convert.ToInt32(r["BookingID"]),
                CustomerId = Convert.ToInt32(r["CustomerID"]),
                CarId = Convert.ToInt32(r["CarID"]),
                PickupDate = Convert.ToDateTime(r["PickupDate"]),
                ReturnDate = Convert.ToDateTime(r["ReturnDate"]),
                DailyRate = Convert.ToDecimal(r["DailyRate"]),
                Status = S(r["Status"]),
                Notes = S(r["Notes"])
            };
        }

        public int Insert(Booking b, int createdBy)
        {
            return Guard(delegate
            {
                return DatabaseHelper.Insert(
                    "INSERT INTO Bookings (CustomerID, CarID, PickupDate, ReturnDate, TotalDays, DailyRate, TotalAmount, Status, Notes, CreatedBy) " +
                    "VALUES (@cust, @car, @pick, @ret, @days, @rate, @total, @status, @notes, @by)",
                    P("@cust", b.CustomerId), P("@car", b.CarId), P("@pick", b.PickupDate.Date), P("@ret", b.ReturnDate.Date),
                    P("@days", b.TotalDays), P("@rate", b.DailyRate), P("@total", b.TotalAmount), P("@status", b.Status),
                    P("@notes", string.IsNullOrWhiteSpace(b.Notes) ? null : b.Notes.Trim()), P("@by", createdBy));
            }, "This booking already exists.", "This booking cannot be saved.");
        }

        public void Update(Booking b)
        {
            Guard(delegate
            {
                Execute(
                    "UPDATE Bookings SET CustomerID=@cust, CarID=@car, PickupDate=@pick, ReturnDate=@ret, TotalDays=@days, " +
                    "DailyRate=@rate, TotalAmount=@total, Status=@status, Notes=@notes WHERE BookingID=@id",
                    P("@id", b.BookingId), P("@cust", b.CustomerId), P("@car", b.CarId), P("@pick", b.PickupDate.Date),
                    P("@ret", b.ReturnDate.Date), P("@days", b.TotalDays), P("@rate", b.DailyRate), P("@total", b.TotalAmount),
                    P("@status", b.Status), P("@notes", string.IsNullOrWhiteSpace(b.Notes) ? null : b.Notes.Trim()));
            }, "", "This booking cannot be saved.");
        }

        public void Delete(int id)
        {
            Guard(delegate { Execute("DELETE FROM Bookings WHERE BookingID = @id", P("@id", id)); },
                  "", "This booking has a rental agreement or payments and cannot be deleted. Cancel it instead.");
        }

        public string GetStatus(int id)
        {
            return S(Scalar("SELECT Status FROM Bookings WHERE BookingID = @id", P("@id", id)));
        }

        /// <summary>Cars that are free for the whole period (no overlapping booking, no maintenance).</summary>
        public DataTable AvailableCars(DateTime pickup, DateTime returnDate, int excludeBookingId)
        {
            return Query(
                "SELECT c.CarID, c.PlateNumber + ' - ' + c.Make + ' ' + c.Model + '   ($' + CONVERT(VARCHAR(12), CAST(c.DailyRate AS DECIMAL(10,2))) + '/day)' AS Display, c.DailyRate " +
                "FROM Cars c WHERE c.Status <> 'Maintenance' " +
                "AND NOT EXISTS (SELECT 1 FROM Bookings b WHERE b.CarID = c.CarID AND b.BookingID <> @ex " +
                "  AND b.Status IN ('Pending', 'Confirmed', 'Issued') AND b.PickupDate <= @ret " +
                "  AND (CASE WHEN b.Status = 'Issued' AND b.ReturnDate < CAST(GETDATE() AS DATE) " +
                "            THEN CAST('9999-12-31' AS DATE) ELSE b.ReturnDate END) >= @pick) " +
                "AND NOT EXISTS (SELECT 1 FROM Maintenance m WHERE m.CarID = c.CarID " +
                "  AND m.Status IN ('Scheduled', 'In Progress') AND m.ServiceDate BETWEEN @pick AND @ret) " +
                "ORDER BY c.PlateNumber",
                P("@pick", pickup.Date), P("@ret", returnDate.Date), P("@ex", excludeBookingId));
        }

        public bool IsCarAvailable(int carId, DateTime pickup, DateTime returnDate, int excludeBookingId)
        {
            DataTable t = AvailableCars(pickup, returnDate, excludeBookingId);
            return t.Select("CarID = " + carId).Length > 0;
        }
    }
}

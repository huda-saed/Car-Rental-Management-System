using System;
using System.Data;

namespace CarRentalManagementSystem
{
    public class MaintenanceRepository : BaseRepository
    {
        public DataTable Search(string text)
        {
            return Query(
                "SELECT m.MaintenanceID, m.CarID, ca.PlateNumber + ' - ' + ca.Make + ' ' + ca.Model AS [Car], m.ServiceType AS [Service], " +
                "CONVERT(VARCHAR(10), m.ServiceDate, 23) AS [Service Date], m.Cost, " +
                "ISNULL(CONVERT(VARCHAR(10), m.NextServiceDate, 23), '') AS [Next Service], m.Status, ISNULL(m.Notes, '') AS Notes " +
                "FROM Maintenance m INNER JOIN Cars ca ON ca.CarID = m.CarID " +
                "WHERE (@s = '' OR ca.PlateNumber LIKE '%' + @s + '%' OR ca.Make LIKE '%' + @s + '%' OR ca.Model LIKE '%' + @s + '%' " +
                "OR m.ServiceType LIKE '%' + @s + '%' OR m.Status LIKE '%' + @s + '%') ORDER BY m.ServiceDate DESC, m.MaintenanceID DESC",
                P("@s", text ?? ""));
        }

        public MaintenanceRecord GetById(int id)
        {
            DataTable t = Query("SELECT * FROM Maintenance WHERE MaintenanceID = @id", P("@id", id));
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            return new MaintenanceRecord
            {
                MaintenanceId = Convert.ToInt32(r["MaintenanceID"]),
                CarId = Convert.ToInt32(r["CarID"]),
                ServiceType = S(r["ServiceType"]),
                ServiceDate = Convert.ToDateTime(r["ServiceDate"]),
                Cost = Convert.ToDecimal(r["Cost"]),
                NextServiceDate = r["NextServiceDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["NextServiceDate"]),
                Status = S(r["Status"]),
                Notes = S(r["Notes"])
            };
        }

        public int Insert(MaintenanceRecord m)
        {
            return DatabaseHelper.Insert(
                "INSERT INTO Maintenance (CarID, ServiceType, ServiceDate, Cost, NextServiceDate, Status, Notes) " +
                "VALUES (@car, @type, @date, @cost, @next, @status, @notes)", Params(m));
        }

        public void Update(MaintenanceRecord m)
        {
            Execute(
                "UPDATE Maintenance SET CarID=@car, ServiceType=@type, ServiceDate=@date, Cost=@cost, NextServiceDate=@next, " +
                "Status=@status, Notes=@notes WHERE MaintenanceID=@id", Params(m));
        }

        public void Delete(int id)
        {
            Execute("DELETE FROM Maintenance WHERE MaintenanceID = @id", P("@id", id));
        }

        /// <summary>Keeps Cars.Status in step with the maintenance records (In Progress = car is in the garage).</summary>
        public void SyncCarStatus(int carId)
        {
            int inProgress = Convert.ToInt32(Scalar(
                "SELECT COUNT(*) FROM Maintenance WHERE CarID = @c AND Status = 'In Progress'", P("@c", carId)));
            string status = S(Scalar("SELECT Status FROM Cars WHERE CarID = @c", P("@c", carId)));
            if (status == Car.Rented) return;
            if (inProgress > 0 && status != Car.InMaintenance)
                Execute("UPDATE Cars SET Status = 'Maintenance' WHERE CarID = @c", P("@c", carId));
            else if (inProgress == 0 && status == Car.InMaintenance)
                Execute("UPDATE Cars SET Status = 'Available' WHERE CarID = @c", P("@c", carId));
        }

        private Microsoft.Data.SqlClient.SqlParameter[] Params(MaintenanceRecord m)
        {
            return new Microsoft.Data.SqlClient.SqlParameter[]
            {
                P("@id", m.MaintenanceId), P("@car", m.CarId), P("@type", m.ServiceType.Trim()), P("@date", m.ServiceDate.Date),
                P("@cost", m.Cost), P("@next", m.NextServiceDate.HasValue ? (object)m.NextServiceDate.Value.Date : null),
                P("@status", m.Status), P("@notes", string.IsNullOrWhiteSpace(m.Notes) ? null : m.Notes.Trim())
            };
        }
    }
}

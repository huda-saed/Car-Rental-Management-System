using System;
using System.Data;

namespace CarRentalManagementSystem
{
    public class AuditRepository : BaseRepository
    {
        public void Add(int? userId, string action, string details)
        {
            Execute("INSERT INTO AuditLog (UserID, Action, Details) VALUES (@u, @a, @d)",
                    P("@u", userId), P("@a", action), P("@d", details));
        }

        public DataTable Recent(int top)
        {
            return Query(
                "SELECT TOP (@n) CONVERT(VARCHAR(19), a.LogDate, 120) AS [Date], ISNULL(u.Username, '-') AS [User], a.Action, ISNULL(a.Details, '') AS Details " +
                "FROM AuditLog a LEFT JOIN Users u ON u.UserID = a.UserID ORDER BY a.LogID DESC", P("@n", top));
        }
    }
}

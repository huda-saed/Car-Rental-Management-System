using System;
using System.Data;

namespace CarRentalManagementSystem
{
    public class UserRepository : BaseRepository
    {
        /// <summary>One row with the login data of a user (or null when the username does not exist).</summary>
        public DataRow FindForLogin(string username)
        {
            DataTable t = Query(
                "SELECT u.UserID, u.Username, u.PasswordHash, u.FullName, u.IsActive, u.FailedAttempts, u.LockedUntil, r.RoleName " +
                "FROM Users u INNER JOIN Roles r ON r.RoleID = u.RoleID WHERE u.Username = @u", P("@u", username));
            return t.Rows.Count == 0 ? null : t.Rows[0];
        }

        public void RegisterFailedLogin(int userId, int maxAttempts, int lockMinutes)
        {
            Execute("UPDATE Users SET FailedAttempts = FailedAttempts + 1, " +
                    "LockedUntil = CASE WHEN FailedAttempts + 1 >= @max THEN DATEADD(MINUTE, @mins, GETDATE()) ELSE LockedUntil END " +
                    "WHERE UserID = @id", P("@id", userId), P("@max", maxAttempts), P("@mins", lockMinutes));
        }

        public void RegisterSuccessfulLogin(int userId)
        {
            Execute("UPDATE Users SET FailedAttempts = 0, LockedUntil = NULL, LastLogin = GETDATE() WHERE UserID = @id", P("@id", userId));
        }

        public DataTable Search(string text)
        {
            return Query(
                "SELECT u.UserID, u.Username, u.FullName AS [Full Name], r.RoleName AS [Role], " +
                "CASE WHEN u.IsActive = 1 THEN 'Active' ELSE 'Disabled' END AS [Status], " +
                "ISNULL(CONVERT(VARCHAR(16), u.LastLogin, 120), 'never') AS [Last Login] " +
                "FROM Users u INNER JOIN Roles r ON r.RoleID = u.RoleID " +
                "WHERE (@s = '' OR u.Username LIKE '%' + @s + '%' OR u.FullName LIKE '%' + @s + '%' OR r.RoleName LIKE '%' + @s + '%') " +
                "ORDER BY u.UserID", P("@s", text ?? ""));
        }

        public DataTable Roles()
        {
            return Query("SELECT RoleID, RoleName FROM Roles ORDER BY RoleID");
        }

        public UserAccount GetById(int id)
        {
            DataTable t = Query("SELECT UserID, Username, FullName, RoleID, IsActive FROM Users WHERE UserID = @id", P("@id", id));
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            return new UserAccount
            {
                UserId = Convert.ToInt32(r["UserID"]),
                Username = S(r["Username"]),
                FullName = S(r["FullName"]),
                RoleId = Convert.ToInt32(r["RoleID"]),
                IsActive = Convert.ToBoolean(r["IsActive"])
            };
        }

        public int Insert(UserAccount u)
        {
            return Guard(delegate
            {
                return DatabaseHelper.Insert(
                    "INSERT INTO Users (Username, PasswordHash, FullName, RoleID, IsActive) VALUES (@u, @h, @n, @r, @a)",
                    P("@u", u.Username.Trim()), P("@h", PasswordHasher.Hash(u.NewPassword)), P("@n", u.FullName.Trim()),
                    P("@r", u.RoleId), P("@a", u.IsActive));
            }, "This username is already taken.", "This user cannot be saved.");
        }

        public void Update(UserAccount u)
        {
            Guard(delegate
            {
                Execute("UPDATE Users SET Username=@u, FullName=@n, RoleID=@r, IsActive=@a, FailedAttempts=0, LockedUntil=NULL WHERE UserID=@id",
                        P("@id", u.UserId), P("@u", u.Username.Trim()), P("@n", u.FullName.Trim()), P("@r", u.RoleId), P("@a", u.IsActive));
                if (!string.IsNullOrEmpty(u.NewPassword))
                    Execute("UPDATE Users SET PasswordHash=@h WHERE UserID=@id", P("@id", u.UserId), P("@h", PasswordHasher.Hash(u.NewPassword)));
            }, "This username is already taken.", "This user cannot be saved.");
        }

        public void Delete(int id)
        {
            Guard(delegate { Execute("DELETE FROM Users WHERE UserID = @id", P("@id", id)); }, "",
                  "This user already has bookings, payments or history and cannot be deleted. Disable the account instead (untick 'Active').");
        }

        public int CountActiveAdministrators()
        {
            return Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Users WHERE RoleID = 1 AND IsActive = 1"));
        }
    }
}

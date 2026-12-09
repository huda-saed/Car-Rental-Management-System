using System;
using System.Data;

namespace CarRentalManagementSystem
{
    /// <summary>Login logic: hashed passwords, disabled accounts and lock-out after 5 wrong passwords.</summary>
    public class AuthService
    {
        private const int MaxAttempts = 5;
        private const int LockMinutes = 5;
        private readonly UserRepository _users = new UserRepository();

        /// <summary>Returns the logged-in user, or null and an error message.</summary>
        public AppUser Login(string username, string password, out string error)
        {
            error = "";
            DataRow row = _users.FindForLogin(username);
            if (row == null)
            {
                error = "Invalid username or password. Please try again.";
                return null;
            }

            int id = Convert.ToInt32(row["UserID"]);
            if (!Convert.ToBoolean(row["IsActive"]))
            {
                error = "This account is disabled. Please contact the administrator.";
                return null;
            }

            if (row["LockedUntil"] != DBNull.Value && Convert.ToDateTime(row["LockedUntil"]) > DateTime.Now)
            {
                int mins = (int)Math.Ceiling((Convert.ToDateTime(row["LockedUntil"]) - DateTime.Now).TotalMinutes);
                error = "Account locked. Try again in " + mins + " minute(s).";
                return null;
            }

            if (!PasswordHasher.Verify(password, Convert.ToString(row["PasswordHash"])))
            {
                _users.RegisterFailedLogin(id, MaxAttempts, LockMinutes);
                int left = MaxAttempts - Convert.ToInt32(row["FailedAttempts"]) - 1;
                error = left > 0 ? "Wrong password. " + left + " attempt(s) left."
                                 : "Account locked for " + LockMinutes + " minutes (too many attempts).";
                return null;
            }

            _users.RegisterSuccessfulLogin(id);
            AppUser user = AppUser.Create(id, Convert.ToString(row["Username"]), Convert.ToString(row["FullName"]),
                                          Convert.ToString(row["RoleName"]));
            Session.CurrentUser = user;
            AuditService.Log("Login", user.Username + " logged in as " + user.RoleName);
            return user;
        }
    }
}

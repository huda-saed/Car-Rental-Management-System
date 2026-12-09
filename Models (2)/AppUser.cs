using System;
using System.Collections.Generic;

namespace CarRentalManagementSystem
{
    /// <summary>
    /// Base class of all logged-in users (INHERITANCE).
    /// Each role is a child class that decides which modules the user may open / edit (POLYMORPHISM).
    /// </summary>
    public abstract class AppUser
    {
        // Encapsulation: the values can be read from outside but only be set inside the class / factory.
        public int UserId { get; protected set; }
        public string Username { get; protected set; }
        public string FullName { get; protected set; }

        public abstract string RoleName { get; }

        /// <summary>Can the user open this module at all?</summary>
        public abstract bool CanAccess(string module);

        /// <summary>Can the user add / edit / delete in this module (otherwise it is read-only)?</summary>
        public virtual bool CanEdit(string module)
        {
            return CanAccess(module);
        }

        protected void Fill(int id, string username, string fullName)
        {
            UserId = id;
            Username = username;
            FullName = fullName;
        }

        /// <summary>Factory: creates the right child class for the role name stored in the database.</summary>
        public static AppUser Create(int id, string username, string fullName, string roleName)
        {
            AppUser user;
            switch (roleName)
            {
                case "Administrator": user = new AdministratorUser(); break;
                case "Accountant": user = new AccountantUser(); break;
                default: user = new BookingAgentUser(); break;
            }
            user.Fill(id, username, fullName);
            return user;
        }
    }

    public class AdministratorUser : AppUser
    {
        public override string RoleName { get { return "Administrator"; } }
        public override bool CanAccess(string module) { return true; }
    }

    public class BookingAgentUser : AppUser
    {
        private static readonly HashSet<string> Allowed = new HashSet<string>
        {
            Modules.Dashboard, Modules.Cars, Modules.Customers, Modules.Bookings,
            Modules.Rentals, Modules.Returns, Modules.Reports
        };

        public override string RoleName { get { return "Booking Agent"; } }
        public override bool CanAccess(string module) { return Allowed.Contains(module); }

        // A booking agent may look at the cars but not change them.
        public override bool CanEdit(string module)
        {
            return module != Modules.Cars && CanAccess(module);
        }
    }

    public class AccountantUser : AppUser
    {
        private static readonly HashSet<string> Allowed = new HashSet<string>
        {
            Modules.Dashboard, Modules.Payments, Modules.Maintenance, Modules.Insurance, Modules.Reports
        };

        public override string RoleName { get { return "Accountant"; } }
        public override bool CanAccess(string module) { return Allowed.Contains(module); }
    }

    /// <summary>The user who is logged in right now.</summary>
    public static class Session
    {
        public static AppUser CurrentUser { get; set; }

        public static int UserId { get { return CurrentUser == null ? 1 : CurrentUser.UserId; } }
    }
}

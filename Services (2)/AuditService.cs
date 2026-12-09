using System;

namespace CarRentalManagementSystem
{
    public static class AuditService
    {
        public static void Log(string action, string details)
        {
            try
            {
                int? uid = Session.CurrentUser == null ? (int?)null : Session.CurrentUser.UserId;
                new AuditRepository().Add(uid, action, details);
            }
            catch { /* the audit log must never stop the real work */ }
        }
    }
}

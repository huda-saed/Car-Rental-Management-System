using System;

namespace CarRentalManagementSystem
{
    /// <summary>Data of a system user while an administrator creates or edits it.</summary>
    public class UserAccount
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
        public string NewPassword { get; set; }     // empty when editing = keep the old password

        public void Validate(bool isNew)
        {
            Validator.Required(Username, "Username", "txtUsername");
            Validator.Length(Username, "Username", 3, 50, "txtUsername");
            if (Username.Contains(" ")) throw new ValidationException("Username cannot contain spaces.", "txtUsername");
            Validator.Required(FullName, "Full name", "txtFullName");
            if (RoleId <= 0) throw new ValidationException("Please choose a role.", "cmbRole");
            if (isNew || !string.IsNullOrEmpty(NewPassword)) Validator.Password(NewPassword, "txtPassword");
        }
    }
}

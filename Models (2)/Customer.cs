using System;

namespace CarRentalManagementSystem
{
    public class Customer : Person
    {
        public int CustomerId { get; set; }
        public string IdNumber { get; set; }
        public string LicenceNumber { get; set; }
        public DateTime LicenceExpiry { get; set; }
        public bool IsBlacklisted { get; set; }
        public string BlacklistReason { get; set; }

        public bool LicenceIsValidOn(DateTime date)
        {
            return LicenceExpiry.Date >= date.Date;
        }

        public override void Validate()
        {
            base.Validate();
            Validator.Required(IdNumber, "ID number", "txtIdNumber");
            Validator.Length(IdNumber, "ID number", 3, 30, "txtIdNumber");
            Validator.Required(LicenceNumber, "Driving licence number", "txtLicenceNumber");
            Validator.Length(LicenceNumber, "Driving licence number", 3, 30, "txtLicenceNumber");
            if (IsBlacklisted && string.IsNullOrWhiteSpace(BlacklistReason))
                throw new ValidationException("Please write the reason for blacklisting this customer.", "txtBlacklistReason");
        }

        /// <summary>A NEW customer must have a licence that is still valid.</summary>
        public void ValidateForRegistration()
        {
            Validate();
            if (LicenceExpiry.Date < DateTime.Today)
                throw new ValidationException("The driving licence has already expired. A customer cannot be registered with an expired licence.", "dtpLicenceExpiry");
        }
    }
}

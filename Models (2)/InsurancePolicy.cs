using System;

namespace CarRentalManagementSystem
{
    public class InsurancePolicy
    {
        public int InsuranceId { get; set; }
        public int CarId { get; set; }
        public string Provider { get; set; }
        public string PolicyNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public decimal Premium { get; set; }

        public void Validate()
        {
            if (CarId <= 0) throw new ValidationException("Please choose a car.", "cmbCar");
            Validator.Required(Provider, "Insurance company", "txtProvider");
            Validator.Required(PolicyNumber, "Policy number", "txtPolicyNumber");
            if (ExpiryDate.Date <= StartDate.Date)
                throw new ValidationException("The expiry date must be after the start date.", "dtpExpiry");
            if (Premium < 0) throw new ValidationException("Premium cannot be negative.", "numPremium");
        }
    }
}

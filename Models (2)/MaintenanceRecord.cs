using System;

namespace CarRentalManagementSystem
{
    public class MaintenanceRecord
    {
        public int MaintenanceId { get; set; }
        public int CarId { get; set; }
        public string ServiceType { get; set; }
        public DateTime ServiceDate { get; set; }
        public decimal Cost { get; set; }
        public DateTime? NextServiceDate { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }

        public void Validate()
        {
            if (CarId <= 0) throw new ValidationException("Please choose a car.", "cmbCar");
            Validator.Required(ServiceType, "Service type", "cmbServiceType");
            if (Cost < 0) throw new ValidationException("Cost cannot be negative.", "numCost");
            if (string.IsNullOrEmpty(Status)) throw new ValidationException("Please choose a status.", "cmbStatus");
            if (NextServiceDate.HasValue && NextServiceDate.Value.Date <= ServiceDate.Date)
                throw new ValidationException("The next service date must be after the service date.", "dtpNextService");
        }
    }
}

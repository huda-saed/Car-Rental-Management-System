using System;

namespace CarRentalManagementSystem
{
    public class Car
    {
        public const string Available = "Available";
        public const string Rented = "Rented";
        public const string InMaintenance = "Maintenance";

        public int CarId { get; set; }
        public string PlateNumber { get; set; }
        public int CategoryId { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public decimal DailyRate { get; set; }
        public int Mileage { get; set; }
        public string ImagePath { get; set; }
        public string Status { get; set; }

        public string DisplayName { get { return Make + " " + Model; } }

        public void Validate()
        {
            Validator.Plate(PlateNumber, "txtPlate");
            if (CategoryId <= 0) throw new ValidationException("Please choose a car category.", "cmbCategory");
            Validator.Required(Make, "Make", "txtMake");
            Validator.Required(Model, "Model", "txtModel");
            if (Year < 1990 || Year > DateTime.Today.Year + 1)
                throw new ValidationException("Year must be between 1990 and " + (DateTime.Today.Year + 1) + ".", "numYear");
            if (DailyRate <= 0) throw new ValidationException("Daily rate must be greater than 0.", "numRate");
            if (string.IsNullOrEmpty(Status)) throw new ValidationException("Please choose the car status.", "cmbStatus");
            if (Mileage < 0) throw new ValidationException("Mileage cannot be negative.", "numMileage");
        }

        /// <summary>Business rule: Rented is set only by the system when a car is issued / returned.</summary>
        public void ValidateStatusChange(string oldStatus)
        {
            if (oldStatus == null || oldStatus == Status) return;
            if (Status == Rented)
                throw new ValidationException("The status 'Rented' is set automatically when a car is issued to a customer.", "cmbStatus");
            if (oldStatus == Rented)
                throw new ValidationException("This car is rented out right now. Process its return first, then change the status.", "cmbStatus");
        }
    }
}

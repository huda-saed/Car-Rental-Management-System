using System;

namespace CarRentalManagementSystem
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int CustomerId { get; set; }
        public int CarId { get; set; }
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }

        public int TotalDays
        {
            get { return Math.Max(1, (ReturnDate.Date - PickupDate.Date).Days); }
        }

        public decimal TotalAmount
        {
            get { return TotalDays * DailyRate; }
        }

        public void Validate(bool isNew)
        {
            if (CustomerId <= 0) throw new ValidationException("Please choose a customer.", "cmbCustomer");
            if (CarId <= 0) throw new ValidationException("Please choose a car. (Use 'Check Availability' after choosing the dates.)", "cmbCar");
            if (ReturnDate.Date <= PickupDate.Date)
                throw new ValidationException("The return date must be AFTER the pick-up date.", "dtpReturn");
            if (isNew && PickupDate.Date < DateTime.Today)
                throw new ValidationException("The pick-up date cannot be in the past.", "dtpPickup");
            if (TotalDays > 365)
                throw new ValidationException("A booking cannot be longer than 365 days.", "dtpReturn");
            if (string.IsNullOrEmpty(Status)) throw new ValidationException("Please choose a status.", "cmbStatus");
        }
    }
}

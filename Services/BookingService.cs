using System;

namespace CarRentalManagementSystem
{
    /// <summary>Business rules of bookings: availability, blacklist, licence validity.</summary>
    public class BookingService
    {
        private readonly BookingRepository _bookings = new BookingRepository();
        private readonly CustomerRepository _customers = new CustomerRepository();
        private readonly CarRepository _cars = new CarRepository();

        public int Create(Booking b)
        {
            b.Validate(true);
            CheckCustomer(b);
            Car car = CheckCar(b, 0);
            b.DailyRate = car.DailyRate;
            int id = _bookings.Insert(b, Session.UserId);
            AuditService.Log("Booking", "Created booking #" + id);
            return id;
        }

        public void Update(Booking b)
        {
            string current = _bookings.GetStatus(b.BookingId);
            if (current != "Pending" && current != "Confirmed")
                throw new ValidationException("Only Pending or Confirmed bookings can be edited. This booking is " + current + ".");
            b.Validate(false);
            CheckCustomer(b);
            Car car = CheckCar(b, b.BookingId);
            Booking old = _bookings.GetById(b.BookingId);
            b.DailyRate = (old != null && old.CarId == b.CarId) ? old.DailyRate : car.DailyRate;
            _bookings.Update(b);
            AuditService.Log("Booking", "Updated booking #" + b.BookingId + " (" + b.Status + ")");
        }

        public void Delete(int bookingId)
        {
            string current = _bookings.GetStatus(bookingId);
            if (current != "Pending" && current != "Cancelled")
                throw new ValidationException("Only Pending or Cancelled bookings can be deleted. Cancel the booking instead.");
            _bookings.Delete(bookingId);
            AuditService.Log("Booking", "Deleted booking #" + bookingId);
        }

        private void CheckCustomer(Booking b)
        {
            Customer c = _customers.GetById(b.CustomerId);
            if (c == null) throw new ValidationException("Customer not found.", "cmbCustomer");
            if (b.Status == "Cancelled") return;
            if (c.IsBlacklisted)
                throw new ValidationException("This customer is BLACKLISTED (" + c.BlacklistReason + ") and cannot make bookings.", "cmbCustomer");
            if (!c.LicenceIsValidOn(b.ReturnDate))
                throw new ValidationException("The driving licence of this customer expires on " + c.LicenceExpiry.ToString("yyyy-MM-dd") +
                                              ", before the return date.", "cmbCustomer");
        }

        private Car CheckCar(Booking b, int excludeId)
        {
            Car car = _cars.GetById(b.CarId);
            if (car == null) throw new ValidationException("Car not found.", "cmbCar");
            if (b.Status != "Cancelled" && !_bookings.IsCarAvailable(b.CarId, b.PickupDate, b.ReturnDate, excludeId))
                throw new ValidationException("This car is NOT available from " + b.PickupDate.ToString("yyyy-MM-dd") + " to " +
                                              b.ReturnDate.ToString("yyyy-MM-dd") + ". Choose other dates or another car.", "cmbCar");
            return car;
        }
    }
}

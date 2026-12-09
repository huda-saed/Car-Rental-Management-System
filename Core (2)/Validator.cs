using System;
using System.Text.RegularExpressions;

namespace CarRentalManagementSystem
{
    /// <summary>Small reusable input checks (throw ValidationException with a clear message).</summary>
    public static class Validator
    {
        private static readonly Regex PhoneRegex = new Regex(@"^\+?[0-9][0-9 \-]{6,18}$", RegexOptions.Compiled);
        private static readonly Regex EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex PlateRegex = new Regex(@"^[A-Za-z0-9\- ]{3,15}$", RegexOptions.Compiled);

        public static void Required(string value, string label, string field)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ValidationException(label + " is required.", field);
        }

        public static void Length(string value, string label, int min, int max, string field)
        {
            string v = (value ?? "").Trim();
            if (v.Length < min || v.Length > max)
                throw new ValidationException(label + " must be between " + min + " and " + max + " characters.", field);
        }

        public static void Phone(string value, string field)
        {
            Required(value, "Phone number", field);
            if (!PhoneRegex.IsMatch(value.Trim()))
                throw new ValidationException("Phone number is not valid. Example: +252 61 5551234", field);
        }

        public static void OptionalEmail(string value, string field)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            if (!EmailRegex.IsMatch(value.Trim()))
                throw new ValidationException("Email address is not valid. Example: name@example.com", field);
        }

        public static void Plate(string value, string field)
        {
            Required(value, "Plate number", field);
            if (!PlateRegex.IsMatch(value.Trim()))
                throw new ValidationException("Plate number may contain only letters, numbers, spaces and '-' (3 to 15 characters).", field);
        }

        public static void Range(decimal value, decimal min, decimal max, string label, string field)
        {
            if (value < min || value > max)
                throw new ValidationException(label + " must be between " + min.ToString("N0") + " and " + max.ToString("N0") + ".", field);
        }

        public static void Password(string value, string field)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 6)
                throw new ValidationException("Password must be at least 6 characters long.", field);
            bool letter = false, digit = false;
            foreach (char c in value)
            {
                if (char.IsLetter(c)) letter = true;
                if (char.IsDigit(c)) digit = true;
            }
            if (!letter || !digit)
                throw new ValidationException("Password must contain at least one letter and one number.", field);
        }
    }
}

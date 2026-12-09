using System;

namespace CarRentalManagementSystem
{
    /// <summary>Base class for any person in the system (INHERITANCE: Customer extends Person).</summary>
    public abstract class Person
    {
        private string _fullName = "";
        private string _phone = "";

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = (value ?? "").Trim(); }
        }

        public string Phone
        {
            get { return _phone; }
            set { _phone = (value ?? "").Trim(); }
        }

        public string Email { get; set; }
        public string Address { get; set; }

        /// <summary>Checks the data of the person. Child classes add their own checks.</summary>
        public virtual void Validate()
        {
            Validator.Required(FullName, "Full name", "txtFullName");
            Validator.Length(FullName, "Full name", 3, 100, "txtFullName");
            Validator.Phone(Phone, "txtPhone");
            Validator.OptionalEmail(Email, "txtEmail");
        }
    }
}

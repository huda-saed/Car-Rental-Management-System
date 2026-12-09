using System;

namespace CarRentalManagementSystem
{
    /// <summary>
    /// Thrown by the model / service classes when the user's input or a business rule is wrong.
    /// FieldName is the Name of the control that should get the focus (for example "txtPhone").
    /// </summary>
    public class ValidationException : Exception
    {
        public string FieldName { get; private set; }

        public ValidationException(string message, string fieldName = null) : base(message)
        {
            FieldName = fieldName;
        }
    }
}

using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Validations
{
    public class PastDateAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            if (value is DateTime dateTime)
            {
                if (dateTime.Date >= DateTime.UtcNow.Date)
                {
                    return new ValidationResult(ErrorMessage ?? "Date must be in the past");
                }
                return ValidationResult.Success;
            }

            return new ValidationResult("Invalid date format");
        }
    }
}



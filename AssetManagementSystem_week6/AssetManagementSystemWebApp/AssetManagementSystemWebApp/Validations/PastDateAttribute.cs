using System.ComponentModel.DataAnnotations;

namespace AssetManagementSystemWebApp.Validations
{
    public class PastDateAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success;

            if (value is DateTime dt)
            {
                if (dt.Date >= DateTime.Today)
                {
                    return new ValidationResult(ErrorMessage ?? "Date must be in the past");
                }
                return ValidationResult.Success;
            }

            return new ValidationResult("Invalid date format");
        }
    }
}

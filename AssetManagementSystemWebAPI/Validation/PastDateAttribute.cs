using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace AssetManagementSystemWebAPI.Validation
{
        public class PastDateAttribute : ValidationAttribute
        {
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            { 
                if (value == null)
                {
                    return ValidationResult.Success;
                }

                if (value is not DateTime date)
                {
                    return new ValidationResult("Invalid date value");
                }

                if (date.Date > DateTime.Today)
                {
                    return new ValidationResult(ErrorMessage
                        ?? "Date cannot be in the future");
                }

                return ValidationResult.Success;
            }
        }
    }




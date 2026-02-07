using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Validations
{
    internal class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(
            object value,
            ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            if (value is not DateTime date)
            {
                return new ValidationResult("Invalid date value");
            }

            if (date.Date <= DateTime.Today)
            {
                return new ValidationResult(
                    ErrorMessage ?? "Date must be in the future");
            }

            return ValidationResult.Success;
        }
    }
}

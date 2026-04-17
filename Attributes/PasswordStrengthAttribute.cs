using System.ComponentModel.DataAnnotations;

namespace Assignment5.Attributes;

public class PasswordStrengthAttribute : ValidationAttribute
{
    protected override ValidationResult?
    IsValid(object? value, ValidationContext validationContext)
    {
        var password = value as string;

        // Empty/null is handled by [Required] on the property, 
        // So we skip validation here
        if (string.IsNullOrEmpty(password))
        {
            return ValidationResult.Success;
        }

        if (password.Length < 8)
        {
            return new ValidationResult("Password must be at least 8 characters.");
        }
        if (!password.Any(char.IsLower))
        {
            return new ValidationResult("Password must contain a lowercase letter.");
        }
        if (!password.Any(char.IsUpper))
        {
            return new ValidationResult("Password must contain an uppercase letter.");
        }
        if(!password.Any(char.IsDigit))
        {
            return new ValidationResult("Password must contain a number.");
        }
        if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
        {
            return new ValidationResult("Password must contain a special character.");
        }
        return ValidationResult.Success;
    }
}
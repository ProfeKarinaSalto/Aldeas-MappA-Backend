using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace mapp.Validation.Attributes;

public class StrongPasswordAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        var password = value.ToString() ?? string.Empty;
        if (string.IsNullOrEmpty(password))
        {
            return ValidationResult.Success;
        }

        if (password.Length < 8 || password.Length > 16)
        {
            return new ValidationResult("La contraseña debe tener entre 8 y 16 caracteres.");
        }

        if (!password.Any(char.IsUpper))
        {
            return new ValidationResult("La contraseña debe contener al menos una letra mayúscula.");
        }

        if (!password.Any(char.IsLower))
        {
            return new ValidationResult("La contraseña debe contener al menos una letra minúscula.");
        }

        if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
        {
            return new ValidationResult("La contraseña debe contener al menos un carácter especial.");
        }

        return ValidationResult.Success;
    }
}

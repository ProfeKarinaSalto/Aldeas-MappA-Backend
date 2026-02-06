using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace mapp.Validation.Attributes;

public class GmailEmailAttribute : ValidationAttribute
{
    private static readonly Regex GmailRegex = new("^[a-zA-Z0-9._%+-]+@gmail\\.com$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        var email = value.ToString()?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(email))
        {
            return ValidationResult.Success;
        }

        if (!GmailRegex.IsMatch(email))
        {
            return new ValidationResult("El email debe ser un correo válido con dominio @gmail.com.");
        }

        return ValidationResult.Success;
    }
}

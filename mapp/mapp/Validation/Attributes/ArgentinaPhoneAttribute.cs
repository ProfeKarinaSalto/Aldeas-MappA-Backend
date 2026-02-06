using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace mapp.Validation.Attributes;

public class ArgentinaPhoneAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        var input = value.ToString()?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(input))
        {
            return ValidationResult.Success;
        }

        var digits = new string(input.Where(char.IsDigit).ToArray());
        if (digits.StartsWith("54"))
        {
            digits = digits.Substring(2);
        }

        if (digits.StartsWith("0"))
        {
            digits = digits.Substring(1);
        }

        if (digits.StartsWith("9") && digits.Length == 11)
        {
            digits = digits.Substring(1);
        }

        if (digits.Length != 10)
        {
            return new ValidationResult("El teléfono debe ser un número argentino válido (10 dígitos). Incluya característica sin cero y número de línea sin 15).");
        }

        return ValidationResult.Success;
    }
}

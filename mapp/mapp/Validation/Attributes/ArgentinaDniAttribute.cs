using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace mapp.Validation.Attributes;

public class ArgentinaDniAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        var dni = value.ToString()?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(dni))
        {
            return ValidationResult.Success;
        }

        if (!dni.All(char.IsDigit))
        {
            return new ValidationResult("El DNI debe contener solo números.");
        }

        if (dni.Length < 7 || dni.Length > 8)
        {
            return new ValidationResult("El DNI debe tener 7 u 8 dígitos.");
        }

        return ValidationResult.Success;
    }
}

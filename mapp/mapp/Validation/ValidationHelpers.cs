using System.Linq;

namespace mapp.Validation;

public static class ValidationHelpers
{
    public static string NormalizeArgentinaPhone(string phone)
    {
        var digits = new string((phone ?? string.Empty).Where(char.IsDigit).ToArray());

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

        return digits;
    }
}

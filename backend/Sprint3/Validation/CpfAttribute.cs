using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Sprint3.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class CpfAttribute : ValidationAttribute
{
    public CpfAttribute() : base("Informe um CPF válido.") { }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string input)
            return ValidationResult.Success;

        var digits = Regex.Replace(input, "\\D", string.Empty);
        if (digits.Length != 11 || digits.All(character => character == digits[0]))
            return new ValidationResult(ErrorMessage);

        var firstDigit = CalculateDigit(digits, 9, 10);
        var secondDigit = CalculateDigit(digits, 10, 11);

        return digits[9] - '0' == firstDigit && digits[10] - '0' == secondDigit
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage);
    }

    private static int CalculateDigit(string digits, int length, int initialWeight)
    {
        var sum = 0;
        for (var index = 0; index < length; index++)
            sum += (digits[index] - '0') * (initialWeight - index);

        var remainder = (sum * 10) % 11;
        return remainder == 10 ? 0 : remainder;
    }
}

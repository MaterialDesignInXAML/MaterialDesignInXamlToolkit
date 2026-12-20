using System.Globalization;

namespace MaterialDesign3Demo.Domain;

public class NotEmptyValidationRule : ValidationRule
{
    public string Message { get; set; } = "Field is required.";

    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        return string.IsNullOrWhiteSpace((value ?? "").ToString())
            ? new ValidationResult(false, Message)
            : ValidationResult.ValidResult;
    }
}

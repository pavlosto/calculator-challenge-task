using CalculatorApp.Services.Enums;

namespace CalculatorApp
{
    public class CalculationSettings
    {
        public bool NegativeNumbersNotAllowed { get; set; }

        public int? ApplyMaxValueFilter { get; set; }

        public string? AlternativeDelimiter { get; set; }

        public Operation Operation { get; set; } = Operation.Add;  // Default to Add operation
    }
}
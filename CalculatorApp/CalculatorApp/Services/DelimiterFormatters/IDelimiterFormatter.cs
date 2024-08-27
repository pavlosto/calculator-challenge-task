namespace CalculatorApp.Services.DelimiterFormatters
{
    public interface IDelimiterFormatter
    {
        bool CanFormat(string inputString);
        (string formattedString, string[]? delimeters) Format(string inputString);
    }
}
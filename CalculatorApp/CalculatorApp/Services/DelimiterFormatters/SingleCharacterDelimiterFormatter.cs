using System.Text.RegularExpressions;

namespace CalculatorApp.Services.DelimiterFormatters
{
    public class SingleCharacterDelimiterFormatter : IDelimiterFormatter
    {
        private static readonly Regex SingleDelimiterPattern = new Regex(@"^//(.)\\n");

        public bool CanFormat(string inputString)
        {
            return SingleDelimiterPattern.IsMatch(inputString);
        }

        public (string formattedString, string[]? delimeters) Format(string inputString)
        {
            var match = SingleDelimiterPattern.Match(inputString);
            if (match.Success)
            {
                var delimiter = match.Groups[1].Value;
                var formattedString = inputString.Substring(match.Length);
                return (formattedString, new[] { delimiter });
            }

            return (inputString, delimeters: null);
        }
    }
}
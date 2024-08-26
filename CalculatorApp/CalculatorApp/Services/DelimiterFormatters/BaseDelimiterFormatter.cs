using System.Text.RegularExpressions;

namespace CalculatorApp.Services.DelimiterFormatters
{
    public abstract class BaseDelimiterFormatter : IDelimiterFormatter
    {
        private readonly Regex _delimiterPattern;

        protected BaseDelimiterFormatter(string pattern)
        {
            _delimiterPattern = new Regex(pattern);
        }

        public bool CanFormat(string inputString)
        {
            return _delimiterPattern.IsMatch(inputString);
        }

        public (string formattedString, string[]? delimeters) Format(string inputString)
        {
            var match = _delimiterPattern.Match(inputString);
            if (match.Success)
            {
                var delimiters = ExtractDelimiters(match);
                var formattedString = inputString.Substring(match.Length);
                return (formattedString, delimiters);
            }

            return (inputString, null);
        }

        protected abstract string[] ExtractDelimiters(Match match);
    }
}
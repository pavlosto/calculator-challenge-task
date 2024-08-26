using CalculatorApp.Services.DelimiterFormatters;

namespace CalculatorApp.Services
{
    public class InputParser : IInputParser
    {
        public const string DefaultDelimiter = ",";
        public const string BackslashNDelimiter = "\\n";

        private readonly string? _alternativeDelimiter;
        private readonly IEnumerable<IDelimiterFormatter>? _formatters;

        public InputParser(string? alternativeDelimiter = null, IEnumerable<IDelimiterFormatter>? formatters = null) 
        {
            _alternativeDelimiter = alternativeDelimiter;
            _formatters = formatters;
        }

        public int[] Parse(string inputString)
        {
            // Handle empty input by returning an empty array
            if (string.IsNullOrEmpty(inputString))
            {
                return Array.Empty<int>();
            }

            string[] delimeters = [DefaultDelimiter , _alternativeDelimiter ?? BackslashNDelimiter];

            if (_formatters != null) 
            {
                foreach (var formatter in _formatters)
                {
                    if (formatter.CanFormat(inputString))
                    {
                        var formatResult = formatter.Format(inputString);

                        inputString = formatResult.formattedString;

                        if (formatResult.delimeters != null) 
                        {
                            delimeters = delimeters.Union(formatResult.delimeters).ToArray();
                        }
    
                        break;
                    }
                }
            }

            // Split the input string by the comma delimiter and newline character
            var numbers = inputString.Split(delimeters, StringSplitOptions.RemoveEmptyEntries);

            // Convert the split strings to integers, handling invalid numbers by converting them to 0
            return numbers.Select(n => int.TryParse(n, out int result) ? result : 0).ToArray();
        }
    }
}
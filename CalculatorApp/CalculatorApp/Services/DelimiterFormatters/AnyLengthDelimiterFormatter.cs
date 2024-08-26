using System.Text.RegularExpressions;

namespace CalculatorApp.Services.DelimiterFormatters
{
    public class AnyLengthDelimiterFormatter : BaseDelimiterFormatter, IDelimiterFormatter
    {
        public AnyLengthDelimiterFormatter()
            : base(@"^//\[(.*?)\]\\n") // Pass the specific regex pattern to the base class
        {
        }

        protected override string[] ExtractDelimiters(Match match)
        {
            return [match.Groups[1].Value]; // Extract the delimiter of any length
        }
    }
}

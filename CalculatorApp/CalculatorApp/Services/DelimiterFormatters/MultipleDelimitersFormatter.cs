using System.Text.RegularExpressions;

namespace CalculatorApp.Services.DelimiterFormatters
{
    public class MultipleDelimitersFormatter : BaseDelimiterFormatter, IDelimiterFormatter
    {
        public MultipleDelimitersFormatter() : base(@"^//(\[(.*?)\])+\\n")
        {
        }

        protected override string[] ExtractDelimiters(Match match)
        {
            var delimiterCaptures = match.Groups[2].Captures;
            var delimiters = new List<string>();

            foreach (Capture capture in delimiterCaptures)
            {
                delimiters.Add(capture.Value);
            }

            return delimiters.ToArray();
        }
    }
}
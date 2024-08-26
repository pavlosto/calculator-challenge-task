namespace CalculatorApp.Services
{
    public class InputParser : IInputParser
    {
        public int[] Parse(string inputString)
        {
            // Handle empty input by returning an empty array
            if (string.IsNullOrEmpty(inputString))
            {
                return Array.Empty<int>();
            }

            // Split the input string by the comma delimiter
            var numbers = inputString.Split(',', StringSplitOptions.RemoveEmptyEntries);

            // Convert the split strings to integers, handling invalid numbers by converting them to 0
            return numbers.Select(n => int.TryParse(n, out int result) ? result : 0).ToArray();
        }
    }
}
namespace CalculatorApp.Services
{
    public class InputSelector : IInputSelector
    {
        private readonly int? _applyMaxValueFilter;

        public InputSelector(int? applyMaxValueFilter)
        {
            _applyMaxValueFilter = applyMaxValueFilter;
        }

        public int[] SelectNumbers(int[] numbers)
        {
            if (numbers == null)
            {
                throw new ArgumentNullException(nameof(numbers));
            }

            if (_applyMaxValueFilter.HasValue)
            {
                return ApplyMaxValueFilter(numbers, _applyMaxValueFilter.Value);
            }

            return numbers;
        }

        private int[] ApplyMaxValueFilter(int[] numbers, int maxValue)
        {
            // Return 0 for numbers greater than the specified max value
            return numbers.Select(n => n > maxValue ? 0 : n).ToArray();
        }
    }
}
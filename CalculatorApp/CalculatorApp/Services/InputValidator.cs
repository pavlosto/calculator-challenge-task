namespace CalculatorApp.Services
{
    public class InputValidator : IInputValidator
    {
        private readonly bool _negativeNumbersNotAllowed;

        public InputValidator(bool negativeNumbersNotAllowed)
        {
            _negativeNumbersNotAllowed = negativeNumbersNotAllowed;
        }

        public void ValidateNumbers(int[] numbers)
        {
            if (numbers == null)
            {
                return;
            }

            if (_negativeNumbersNotAllowed)
            {
                ValidateNoNegativeNumbers(numbers);
            }
        }

        private void ValidateNoNegativeNumbers(int[] numbers)
        {
            var negativeNumbers = numbers.Where(n => n < 0).ToArray();

            if (negativeNumbers.Any())
            {
                throw new ArgumentException($"Negative numbers not allowed: {string.Join(", ", negativeNumbers)}");
            }
        }
    }
}
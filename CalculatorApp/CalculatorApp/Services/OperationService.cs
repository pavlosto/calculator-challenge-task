using CalculatorApp.Services.Enums;

namespace CalculatorApp.Services
{
    public class OperationService : IOperationService
    {
        public int Calculate(int[] numbers, Operation operation)
        {
            if (numbers == null || numbers.Length == 0)
            {
                return 0;
            }

            if (operation != Operation.Add)
            {
                throw new ArgumentException("Only the Add operation is supported.");
            }

            if (numbers.Length > 2)
            {
                throw new ArgumentException("This method only supports adding up to two numbers.");
            }

            int result = 0;

            foreach (var number in numbers)
            {
                result += number;
            }

            return result;
        }
    }
}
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

            int result = operation == Operation.Multiply ? 1 : numbers[0];

            for (int i = operation == Operation.Multiply ? 0 : 1; i < numbers.Length; i++)
            {
                switch (operation)
                {
                    case Operation.Add:
                        result += numbers[i];
                        break;
                    case Operation.Subtract:
                        result -= numbers[i];
                        break;
                    case Operation.Multiply:
                        result *= numbers[i];
                        break;
                    case Operation.Divide:
                        if (numbers[i] == 0)
                        {
                            throw new DivideByZeroException("Cannot divide by zero.");
                        }
                        result /= numbers[i];
                        break;
                    default:
                        throw new ArgumentException("Unsupported operation.");
                }
            }

            return result;
        }
    }
}
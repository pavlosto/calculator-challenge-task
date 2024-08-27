using CalculatorApp.Services.Enums;

namespace CalculatorApp.Services
{
    public interface IOperationService
    {
        int Calculate(int[] numbers, Operation operation);
    }
}
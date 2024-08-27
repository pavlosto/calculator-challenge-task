using CalculatorApp.Services.Enums;

namespace CalculatorApp.Services
{
    public interface IFormulaBuilder
    {
        string GetFormula(int[] numbers, int result, Operation operation);
    }
}
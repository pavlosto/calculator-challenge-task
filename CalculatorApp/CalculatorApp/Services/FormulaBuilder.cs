using System.Text;
using CalculatorApp.Services.Enums;

namespace CalculatorApp.Services
{
    public class FormulaBuilder : IFormulaBuilder
    {
        public string GetFormula(int[] numbers, int result, Operation operation)
        {
            if (numbers == null || numbers.Length == 0)
            {
                return null;
            }

            var formula = new StringBuilder();

            for (int i = 0; i < numbers.Length; i++)
            {
                formula.Append(numbers[i]);

                if (i < numbers.Length - 1)
                {
                    formula.Append(GetOperatorSymbol(operation));
                }
            }

            formula.Append($" = {result}");

            return formula.ToString();
        }

        private string GetOperatorSymbol(Operation operation)
        {
            return operation switch
            {
                Operation.Add => " + ",
                Operation.Subtract => " - ",
                Operation.Multiply => " * ",
                Operation.Divide => " / ",
                _ => throw new ArgumentException("Unsupported operation.")
            };
        }
    }
}
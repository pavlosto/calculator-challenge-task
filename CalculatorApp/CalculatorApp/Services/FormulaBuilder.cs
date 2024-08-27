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

            if (operation != Operation.Add)
            {
                throw new ArgumentException("Only the Add operation is supported.");
            }

            var formula = new StringBuilder();

            for (int i = 0; i < numbers.Length; i++)
            {
                formula.Append(numbers[i]);

                if (i < numbers.Length - 1)
                {
                    formula.Append(" + ");
                }
            }

            formula.Append($" = {result}");

            return formula.ToString();
        }
    }
}
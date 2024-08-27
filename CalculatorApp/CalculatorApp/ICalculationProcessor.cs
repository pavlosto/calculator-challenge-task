namespace CalculatorApp
{
    public interface ICalculationProcessor
    {
        (int Result, string Formula) Calculate(string inputString);
    }
}
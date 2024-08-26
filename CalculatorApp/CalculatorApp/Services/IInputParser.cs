namespace CalculatorApp.Services
{
    public interface IInputParser
    {
        int[] Parse(string inputString);
    }
}
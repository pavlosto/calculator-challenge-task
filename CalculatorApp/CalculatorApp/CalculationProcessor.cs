using System.ComponentModel.DataAnnotations;
using CalculatorApp.Services;
using CalculatorApp.Services.Enums;

namespace CalculatorApp
{
    public class CalculationProcessor: ICalculationProcessor
    {
        private readonly IInputParser _parser;
        private readonly IOperationService _operationService;

        public CalculationProcessor(IInputParser parser, IOperationService operationService)
        {
            _parser = parser ?? throw new ArgumentNullException(nameof(parser));
            _operationService = operationService ?? throw new ArgumentNullException(nameof(operationService));
        }

        public int Calculate(string inputString)
        {
            var inputNumbers = _parser.Parse(inputString);
            var result = _operationService.Calculate(inputNumbers, Operation.Add);
            return result;
        }
    }
}
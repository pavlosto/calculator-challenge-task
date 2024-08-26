using CalculatorApp.Services;
using CalculatorApp.Services.Enums;

namespace CalculatorApp
{
    public class CalculationProcessor: ICalculationProcessor
    {
        private readonly IInputParser _parser;
        private readonly IInputValidator _validator;
        private readonly IOperationService _operationService;

        public CalculationProcessor(IInputParser parser, IInputValidator validator, IOperationService operationService)
        {
            _parser = parser ?? throw new ArgumentNullException(nameof(parser));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _operationService = operationService ?? throw new ArgumentNullException(nameof(operationService));
        }

        public int Calculate(string inputString)
        {
            var inputNumbers = _parser.Parse(inputString);
            _validator.ValidateNumbers(inputNumbers);
            var result = _operationService.Calculate(inputNumbers, Operation.Add);
            return result;
        }
    }
}
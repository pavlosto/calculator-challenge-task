using CalculatorApp.Services;
using CalculatorApp.Services.Enums;

namespace CalculatorApp
{
    public class CalculationProcessor: ICalculationProcessor
    {
        private readonly IInputParser _parser;
        private readonly IInputValidator _validator;
        private readonly IInputSelector _selector;
        private readonly IOperationService _operationService;
        private readonly IFormulaBuilder _formulaBuilder;
        private readonly Operation _operation;

        public CalculationProcessor(IInputParser parser, IInputValidator validator, IInputSelector selector, IOperationService operationService, IFormulaBuilder formulaBuilder, Operation operation)
        {
            _parser = parser ?? throw new ArgumentNullException(nameof(parser));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _selector = selector ?? throw new ArgumentNullException(nameof(selector));
            _operationService = operationService ?? throw new ArgumentNullException(nameof(operationService));
            _formulaBuilder = formulaBuilder ?? throw new ArgumentNullException(nameof(formulaBuilder));
            _operation = operation;
        }

        public (int Result, string Formula) Calculate(string inputString)
        {
            var inputNumbers = _parser.Parse(inputString);
            _validator.ValidateNumbers(inputNumbers);
            inputNumbers = _selector.SelectNumbers(inputNumbers);

            var result = _operationService.Calculate(inputNumbers, _operation);
            var formula = _formulaBuilder.GetFormula(inputNumbers, result, _operation);

            return (result, formula);
        }
    }
}
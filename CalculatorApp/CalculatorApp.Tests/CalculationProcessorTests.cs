using CalculatorApp.Services;
using CalculatorApp.Services.Enums;
using Moq;

namespace CalculatorApp.Tests
{
    [TestFixture]
    public class CalculationProcessorTests
    {
        private Mock<IInputParser> _mockParser;
        private Mock<IInputValidator> _mockValidator;
        private Mock<IInputSelector> _mockSelector;
        private Mock<IOperationService> _mockOperationService;
        private Mock<IFormulaBuilder> _mockFormulaBuilder;
        private ICalculationProcessor _calculationProcessor;

        [SetUp]
        public void SetUp()
        {
            _mockParser = new Mock<IInputParser>();
            _mockValidator = new Mock<IInputValidator>();
            _mockSelector = new Mock<IInputSelector>();
            _mockOperationService = new Mock<IOperationService>();
            _mockFormulaBuilder = new Mock<IFormulaBuilder>();
            _calculationProcessor = new CalculationProcessor(_mockParser.Object, _mockValidator.Object, _mockSelector.Object, _mockOperationService.Object, _mockFormulaBuilder.Object, Operation.Add);
        }

        [Test]
        public void Constructor_WithNullParser_ThrowsArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CalculationProcessor(null, _mockValidator.Object, _mockSelector.Object, _mockOperationService.Object, _mockFormulaBuilder.Object, Operation.Add));
        }

        [Test]
        public void Constructor_WithNullValidator_ThrowsArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CalculationProcessor(_mockParser.Object, null, _mockSelector.Object, _mockOperationService.Object, _mockFormulaBuilder.Object, Operation.Add));
        }

        [Test]
        public void Constructor_WithNullSelector_ThrowsArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CalculationProcessor(_mockParser.Object, _mockValidator.Object, null, _mockOperationService.Object, _mockFormulaBuilder.Object, Operation.Add));
        }

        [Test]
        public void Constructor_WithNullOperationService_ThrowsArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CalculationProcessor(_mockParser.Object, _mockValidator.Object, _mockSelector.Object, null, _mockFormulaBuilder.Object, Operation.Add));
        }

        [Test]
        public void Constructor_WithNullFormulaBuilder_ThrowsArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CalculationProcessor(_mockParser.Object, _mockValidator.Object, _mockSelector.Object, _mockOperationService.Object, null, Operation.Add));
        }

        [Test]
        public void Calculate_WithValidInputString_ReturnsExpectedResult()
        {
            // Arrange
            var inputString = "1,2";
            var parsedNumbers = new[] { 1, 2 };
            var expectedResult = 3;

            _mockParser.Setup(p => p.Parse(inputString)).Returns(parsedNumbers);
            _mockSelector.Setup(p => p.SelectNumbers(parsedNumbers)).Returns(parsedNumbers);
            _mockOperationService.Setup(o => o.Calculate(parsedNumbers, Operation.Add)).Returns(expectedResult);

            // Act
            var result = _calculationProcessor.Calculate(inputString);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(result.Result));
        }

        [Test]
        public void Calculate_WhenParserThrowsException_PropagatesException()
        {
            // Arrange
            var inputString = "invalid";
            _mockParser.Setup(p => p.Parse(inputString)).Throws<FormatException>();

            // Act & Assert
            Assert.Throws<FormatException>(() => _calculationProcessor.Calculate(inputString));
        }

        [Test]
        public void Calculate_WhenOperationServiceThrowsException_PropagatesException()
        {
            // Arrange
            var inputString = "1,2";
            var parsedNumbers = new[] { 1, 2 };

            _mockParser.Setup(p => p.Parse(inputString)).Returns(parsedNumbers);
            _mockSelector.Setup(p => p.SelectNumbers(parsedNumbers)).Returns(parsedNumbers);
            _mockOperationService.Setup(o => o.Calculate(parsedNumbers, Operation.Add)).Throws<ArgumentException>();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _calculationProcessor.Calculate(inputString));
        }

        [Test]
        public void Calculate_WithEmptyInputString_ReturnsExpectedResult()
        {
            // Arrange
            var inputString = "";
            var parsedNumbers = Array.Empty<int>();
            var expectedResult = 0;

            _mockParser.Setup(p => p.Parse(inputString)).Returns(parsedNumbers);
            _mockSelector.Setup(p => p.SelectNumbers(parsedNumbers)).Returns(parsedNumbers);
            _mockOperationService.Setup(o => o.Calculate(parsedNumbers, Operation.Add)).Returns(expectedResult);

            // Act
            var result = _calculationProcessor.Calculate(inputString);

            // Assert
            Assert.That(expectedResult, Is.EqualTo(result.Result));
        }

        [Test]
        public void Calculate_WithValidInput_ReturnsCorrectResultAndFormula()
        {
            // Arrange
            string inputString = "1,2,3";
            var parsedNumbers = new[] { 1, 2, 3 };
            var selectedNumbers = new[] { 1, 2, 3 };
            var result = 6;
            var expectedFormula = "1 + 2 + 3 = 6";

            _mockParser.Setup(p => p.Parse(inputString)).Returns(parsedNumbers);
            _mockSelector.Setup(s => s.SelectNumbers(parsedNumbers)).Returns(selectedNumbers);
            _mockOperationService.Setup(o => o.Calculate(selectedNumbers, Operation.Add)).Returns(result);
            _mockFormulaBuilder.Setup(f => f.GetFormula(selectedNumbers, result, Operation.Add)).Returns(expectedFormula);

            // Act
            var calculationResult = _calculationProcessor.Calculate(inputString);

            // Assert
            Assert.That(calculationResult.Result, Is.EqualTo(result));
            Assert.That(calculationResult.Formula, Is.EqualTo(expectedFormula));
        }

        [Test]
        public void Calculate_WhenValidatorThrowsException_ThrowsException()
        {
            // Arrange
            string inputString = "1,-2,3";
            var parsedNumbers = new[] { 1, -2, 3 };

            _mockParser.Setup(p => p.Parse(inputString)).Returns(parsedNumbers);
            _mockValidator.Setup(v => v.ValidateNumbers(parsedNumbers)).Throws<ArgumentException>();

            // Act & Assert
            Assert.That(() => _calculationProcessor.Calculate(inputString), Throws.ArgumentException);
        }

        [Test]
        public void Calculate_WithEmptyInput_ReturnsZeroAndEmptyFormula()
        {
            // Arrange
            string inputString = "";
            var parsedNumbers = Array.Empty<int>();
            var selectedNumbers = Array.Empty<int>();
            var result = 0;
            var expectedFormula = " = 0";

            _mockParser.Setup(p => p.Parse(inputString)).Returns(parsedNumbers);
            _mockSelector.Setup(s => s.SelectNumbers(parsedNumbers)).Returns(selectedNumbers);
            _mockOperationService.Setup(o => o.Calculate(selectedNumbers, Operation.Add)).Returns(result);
            _mockFormulaBuilder.Setup(f => f.GetFormula(selectedNumbers, result, Operation.Add)).Returns(expectedFormula);

            // Act
            var calculationResult = _calculationProcessor.Calculate(inputString);

            // Assert
            Assert.That(calculationResult.Result, Is.EqualTo(result));
            Assert.That(calculationResult.Formula, Is.EqualTo(expectedFormula));
        }

        [Test]
        public void Calculate_WithSingleNumber_ReturnsNumberAndCorrectFormula()
        {
            // Arrange
            string inputString = "5";
            var parsedNumbers = new[] { 5 };
            var selectedNumbers = new[] { 5 };
            var result = 5;
            var expectedFormula = "5 = 5";

            _mockParser.Setup(p => p.Parse(inputString)).Returns(parsedNumbers);
            _mockSelector.Setup(s => s.SelectNumbers(parsedNumbers)).Returns(selectedNumbers);
            _mockOperationService.Setup(o => o.Calculate(selectedNumbers, Operation.Add)).Returns(result);
            _mockFormulaBuilder.Setup(f => f.GetFormula(selectedNumbers, result, Operation.Add)).Returns(expectedFormula);

            // Act
            var calculationResult = _calculationProcessor.Calculate(inputString);

            // Assert
            Assert.That(calculationResult.Result, Is.EqualTo(result));
            Assert.That(calculationResult.Formula, Is.EqualTo(expectedFormula));
        }

        [Test]
        public void Calculate_WithNegativeNumbers_ReturnsCorrectResultAndFormula()
        {
            // Arrange
            string inputString = "-1,-2,3";
            var parsedNumbers = new[] { -1, -2, 3 };
            var selectedNumbers = new[] { -1, -2, 3 };
            var result = 0;
            var expectedFormula = "-1 + -2 + 3 = 0";

            _mockParser.Setup(p => p.Parse(inputString)).Returns(parsedNumbers);
            _mockSelector.Setup(s => s.SelectNumbers(parsedNumbers)).Returns(selectedNumbers);
            _mockOperationService.Setup(o => o.Calculate(selectedNumbers, Operation.Add)).Returns(result);
            _mockFormulaBuilder.Setup(f => f.GetFormula(selectedNumbers, result, Operation.Add)).Returns(expectedFormula);

            // Act
            var calculationResult = _calculationProcessor.Calculate(inputString);

            // Assert
            Assert.That(calculationResult.Result, Is.EqualTo(result));
            Assert.That(calculationResult.Formula, Is.EqualTo(expectedFormula));
        }
    }
}
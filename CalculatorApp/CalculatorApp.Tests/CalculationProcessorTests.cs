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
        private ICalculationProcessor _calculationProcessor;

        [SetUp]
        public void SetUp()
        {
            _mockParser = new Mock<IInputParser>();
            _mockValidator = new Mock<IInputValidator>();
            _mockSelector = new Mock<IInputSelector>();
            _mockOperationService = new Mock<IOperationService>();
            _calculationProcessor = new CalculationProcessor(_mockParser.Object, _mockValidator.Object, _mockSelector.Object, _mockOperationService.Object);
        }

        [Test]
        public void Constructor_WithNullParser_ThrowsArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CalculationProcessor(null, _mockValidator.Object, _mockSelector.Object, _mockOperationService.Object));
        }

        [Test]
        public void Constructor_WithNullValidator_ThrowsArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CalculationProcessor(_mockParser.Object, null, _mockSelector.Object, _mockOperationService.Object));
        }

        [Test]
        public void Constructor_WithNullSelector_ThrowsArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CalculationProcessor(_mockParser.Object, _mockValidator.Object, null, _mockOperationService.Object));
        }

        [Test]
        public void Constructor_WithNullOperationService_ThrowsArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CalculationProcessor(_mockParser.Object, _mockValidator.Object, _mockSelector.Object, null));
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
            Assert.That(expectedResult, Is.EqualTo(result));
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
            Assert.That(expectedResult, Is.EqualTo(result));
        }
    }
}
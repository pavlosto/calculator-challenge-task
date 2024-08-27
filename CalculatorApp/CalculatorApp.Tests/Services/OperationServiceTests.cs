using CalculatorApp.Services.Enums;
using CalculatorApp.Services;

namespace CalculatorApp.Tests.Services
{
    public class OperationServiceTests
    {
        private IOperationService _operationService;

        [SetUp]
        public void SetUp()
        {
            _operationService = new OperationService();
        }

        [Test]
        public void Calculate_WithNullNumbers_ReturnsZero()
        {
            // Arrange
            int[] numbers = null;

            // Act
            int result = _operationService.Calculate(numbers, Operation.Add);

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void Calculate_WithEmptyArray_ReturnsZero()
        {
            // Arrange
            int[] numbers = new int[] { };

            // Act
            int result = _operationService.Calculate(numbers, Operation.Add);

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void Calculate_WithValidNumbers_ReturnsSum()
        {
            // Arrange
            int[] numbers = new int[] { 2, 3 };

            // Act
            int result = _operationService.Calculate(numbers, Operation.Add);

            // Assert
            Assert.That(result, Is.EqualTo(5));
        }

        [Test]
        public void Calculate_WithOneNumber_ReturnsTheNumberItself()
        {
            // Arrange
            int[] numbers = new int[] { 7 };

            // Act
            int result = _operationService.Calculate(numbers, Operation.Add);

            // Assert
            Assert.That(result, Is.EqualTo(7));
        }

        [Test]
        public void Calculate_WithNegativeNumbers_ReturnsCorrectSum()
        {
            // Arrange
            int[] numbers = new int[] { -2, -3 };

            // Act
            int result = _operationService.Calculate(numbers, Operation.Add);

            // Assert
            Assert.That(result, Is.EqualTo(-5));
        }

        [Test]
        public void Calculate_WithMoreThanTwoNumbers_DoesNotThrowException()
        {
            // Arrange
            int[] numbers = new int[] { 1, 2, 3 };

            // Act & Assert
            Assert.DoesNotThrow(() => _operationService.Calculate(numbers, Operation.Add));
        }

        [Test]
        public void Calculate_WithFiveValidNumbers_ReturnsSum()
        {
            // Arrange
            int[] numbers = new int[] { 1, 2, 3, 4, 5 };

            // Act
            int result = _operationService.Calculate(numbers, Operation.Add);

            // Assert
            Assert.That(result, Is.EqualTo(15));
        }

        [Test]
        public void Calculate_SubtractOperation_ReturnsCorrectResult()
        {
            // Arrange
            int[] numbers = { 10, 2, 3 };
            var operation = Operation.Subtract;
            int expected = 5;

            // Act
            var result = _operationService.Calculate(numbers, operation);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Calculate_MultiplyOperation_ReturnsCorrectResult()
        {
            // Arrange
            int[] numbers = { 2, 3, 4 };
            var operation = Operation.Multiply;
            int expected = 24;

            // Act
            var result = _operationService.Calculate(numbers, operation);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Calculate_DivideOperation_ReturnsCorrectResult()
        {
            // Arrange
            int[] numbers = { 20, 5 };
            var operation = Operation.Divide;
            int expected = 4;

            // Act
            var result = _operationService.Calculate(numbers, operation);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Calculate_DivideByZero_ThrowsDivideByZeroException()
        {
            // Arrange
            int[] numbers = { 20, 0 };
            var operation = Operation.Divide;

            // Act & Assert
            Assert.That(() => _operationService.Calculate(numbers, operation), Throws.Exception.TypeOf<DivideByZeroException>());
        }

        [Test]
        public void Calculate_SubtractOperation_WithSingleNumber_ReturnsTheSameNumber()
        {
            // Arrange
            int[] numbers = { 10 };
            var operation = Operation.Subtract;
            int expected = 10;

            // Act
            var result = _operationService.Calculate(numbers, operation);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Calculate_MultiplyOperation_WithSingleNumber_ReturnsTheSameNumber()
        {
            // Arrange
            int[] numbers = { 10 };
            var operation = Operation.Multiply;
            int expected = 10;

            // Act
            var result = _operationService.Calculate(numbers, operation);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Calculate_DivideOperation_WithSingleNumber_ReturnsTheSameNumber()
        {
            // Arrange
            int[] numbers = { 10 };
            var operation = Operation.Divide;
            int expected = 10;

            // Act
            var result = _operationService.Calculate(numbers, operation);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Calculate_MultiplyOperation_WithZeroInArray_ReturnsZero()
        {
            // Arrange
            int[] numbers = { 2, 0, 4 };
            var operation = Operation.Multiply;
            int expected = 0;

            // Act
            var result = _operationService.Calculate(numbers, operation);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }
    }
}
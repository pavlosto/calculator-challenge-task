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
    }
}
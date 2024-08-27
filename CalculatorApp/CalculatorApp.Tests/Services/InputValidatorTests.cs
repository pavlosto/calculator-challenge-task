using CalculatorApp.Services;

namespace CalculatorApp.Tests.Services
{
    [TestFixture]
    public class InputValidatorTests
    {
        private IInputValidator _inputValidator;

        [SetUp]
        public void Setup()
        {
            _inputValidator = new InputValidator(true);
        }

        [Test]
        public void ValidateNoNegativeNumbers_ShouldNotThrowException_WhenNumbersArrayIsNull()
        {
            // Arrange
            int[] numbers = null;

            // Act & Assert
            Assert.DoesNotThrow(() => _inputValidator.ValidateNumbers(numbers));
        }

        [Test]
        public void ValidateNoNegativeNumbers_ShouldNotThrowException_WhenNumbersArrayIsEmpty()
        {
            // Arrange
            var numbers = Array.Empty<int>();

            // Act & Assert
            Assert.DoesNotThrow(() => _inputValidator.ValidateNumbers(numbers));
        }

        [Test]
        public void ValidateNoNegativeNumbers_ShouldThrowException_WhenAtLeastOneNegativeNumberIsPresent()
        {
            // Arrange
            var numbers = new[] { 1, -2, 3, -4 };

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => _inputValidator.ValidateNumbers(numbers));
            Assert.That(ex.Message, Is.EqualTo("Negative numbers not allowed: -2, -4"));
        }

        [Test]
        public void ValidateNoNegativeNumbers_ShouldNotThrowException_WhenNoNegativeNumbersArePresent()
        {
            // Arrange
            var numbers = new[] { 1, 2, 3, 4 };

            // Act & Assert
            Assert.DoesNotThrow(() => _inputValidator.ValidateNumbers(numbers));
        }

        [Test]
        public void ValidateNoNegativeNumbers_ShouldThrowException_WhenAllNumbersAreNegative()
        {
            // Arrange
            var numbers = new[] { -1, -2, -3, -4 };

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => _inputValidator.ValidateNumbers(numbers));
            Assert.That(ex.Message, Is.EqualTo("Negative numbers not allowed: -1, -2, -3, -4"));
        }

        [Test]
        public void ValidateNoNegativeNumbers_ShouldNotThrowException_WhenNoNegativeNumbersOptionIsDisabled()
        {
            // Arrange
            var inputValidator = new InputValidator(false);
            var numbers = new[] { -1, -2, -3, -4 };

            // Act & Assert
            Assert.DoesNotThrow(() => inputValidator.ValidateNumbers(numbers));
        }
    }
}
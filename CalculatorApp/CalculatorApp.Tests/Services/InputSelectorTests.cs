using CalculatorApp.Services;

namespace CalculatorApp.Tests.Services
{
    [TestFixture]
    public class InputSelectorTests
    {
        private IInputSelector _inputSelector;

        [SetUp]
        public void Setup()
        {
            _inputSelector = new InputSelector(1000);
        }

        [Test]
        public void SelectNumbers_ShouldReturnNumbersLessThanOrEqualToMaxValue()
        {
            // Arrange
            var numbers = new[] { 500, 1001, 999, 1000, 1500 };

            // Act
            var result = _inputSelector.SelectNumbers(numbers);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 500, 0, 999, 1000, 0 }));
        }

        [Test]
        public void SelectNumbers_ShouldReturnArrayWithAllZeros_WhenAllNumbersAreGreaterThanMaxValue()
        {
            // Arrange
            var numbers = new[] { 1001, 1500, 2000 };

            // Act
            var result = _inputSelector.SelectNumbers(numbers);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 0, 0, 0 }));
        }

        [Test]
        public void SelectNumbers_ShouldReturnOriginalArray_WhenNoMaxValueIsSet()
        {
            // Arrange
            var inputSelector = new InputSelector(null);
            var numbers = new[] { 500, 1001, 999, 1000, 1500 };

            // Act
            var result = inputSelector.SelectNumbers(numbers);

            // Assert
            Assert.That(result, Is.EqualTo(numbers));
        }

        [Test]
        public void SelectNumbers_ShouldThrowArgumentNullException_WhenNumbersArrayIsNull()
        {
            // Arrange
            int[] numbers = null;

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _inputSelector.SelectNumbers(numbers));
        }

        [Test]
        public void SelectNumbers_ShouldReturnEmptyArray_WhenNumbersArrayIsEmpty()
        {
            // Arrange
            var numbers = Array.Empty<int>();

            // Act
            var result = _inputSelector.SelectNumbers(numbers);

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public void SelectNumbers_ShouldReturnNumbers_WhenMaxValueIsNegative()
        {
            // Arrange
            var inputSelector = new InputSelector(-1);
            var numbers = new[] { -10, -5, 0, 5, 10 };

            // Act
            var result = inputSelector.SelectNumbers(numbers);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { -10, -5, 0, 0, 0 }));
        }
    }
}
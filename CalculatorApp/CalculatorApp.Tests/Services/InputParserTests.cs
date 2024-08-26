using CalculatorApp.Services;

namespace CalculatorApp.Tests.Services
{
    [TestFixture]
    public class InputParserTests
    {
        private IInputParser _inputParser;

        [SetUp]
        public void SetUp()
        {
            _inputParser = new InputParser();
        }

        [Test]
        public void Parse_WithEmptyString_ReturnsEmptyArray()
        {
            // Arrange
            string input = string.Empty;

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result.Length, Is.EqualTo(0));
        }

        [Test]
        public void Parse_WithNullString_ReturnsEmptyArray()
        {
            // Arrange
            string input = null;

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result.Length, Is.EqualTo(0));
        }

        [Test]
        public void Parse_WithValidCommaSeparatedNumbers_ReturnsIntegerArray()
        {
            // Arrange
            string input = "1,2,3";

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 2, 3 }));
        }

        [Test]
        public void Parse_WithSingleNumber_ReturnsArrayWithOneElement()
        {
            // Arrange
            string input = "5";

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 5 }));
        }

        [Test]
        public void Parse_WithInvalidNumbers_ReturnsArrayWithZeros()
        {
            // Arrange
            string input = "a,1,!,3";

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 0, 1, 0, 3 }));
        }

        [Test]
        public void Parse_WithMixedValidAndInvalidNumbers_ReturnsCorrectArray()
        {
            // Arrange
            string input = "2,b,4,c";

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 2, 0, 4, 0 }));
        }

        [Test]
        public void Parse_WithMultipleCommas_ReturnsCorrectArrayIgnoringEmptyEntries()
        {
            // Arrange
            string input = "1,,2,,3";

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 2, 3 }));
        }
    }
}
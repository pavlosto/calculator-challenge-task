using CalculatorApp.Services;
using CalculatorApp.Services.DelimiterFormatters;
using Moq;

namespace CalculatorApp.Tests.Services
{
    [TestFixture]
    public class InputParserTests
    {
        private IInputParser _inputParser;
        private IInputParser _inputParserWithPipeDelimiter;

        [SetUp]
        public void SetUp()
        {
            _inputParser = new InputParser();
            _inputParserWithPipeDelimiter = new InputParser("|");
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

        [Test]
        public void Parse_WithValidBackslashNDelimiterSeparatedNumbers_ReturnsIntegerArray()
        {
            // Arrange
            string input = "1\\n2\\n3";

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 2, 3 }));
        }

        [Test]
        public void Parse_WithMixedCommaAndBackslashNDelimiter_ReturnsIntegerArray()
        {
            // Arrange
            string input = "1,2\\n3";

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 2, 3 }));
        }

        [Test]
        public void Parse_WithMixedCommaAndBackslashNDelimiterAndInvalidNumbers_ReturnsCorrectArray()
        {
            // Arrange
            string input = "a,1,\\n,!,3";

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 0, 1, 0, 3 }));
        }

        [Test]
        public void Parse_WithMixedCommaAndBackslashNDelimiterAndValidAndInvalidNumbers_ReturnsCorrectArray()
        {
            // Arrange
            string input = "2,b\\n4,c";

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 2, 0, 4, 0 }));
        }

        [Test]
        public void Parse_WithMultipleCommasAndBackslashNDelimiter_ReturnsCorrectArrayIgnoringEmptyEntries()
        {
            // Arrange
            string input = "1,,\\n2\\n,,3";

            // Act
            var result = _inputParser.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 2, 3 }));
        }

        [Test]
        public void Parse_InputWithPipeDelimiter_ReturnsParsedNumbers()
        {
            // Arrange
            string input = "1|2|3";

            // Act
            var result = _inputParserWithPipeDelimiter.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 2, 3 }));
        }

        [Test]
        public void Parse_InputWithPipeAndCommaDelimiters_ReturnsParsedNumbers()
        {
            // Arrange
            string input = "1,2|3";

            // Act
            var result = _inputParserWithPipeDelimiter.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 2, 3 }));
        }

        [Test]
        public void Parse_InputWithInvalidNumber_ReturnsZeroForInvalidNumber()
        {
            // Arrange
            string input = "1|abc|3";

            // Act
            var result = _inputParserWithPipeDelimiter.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 0, 3 }));
        }

        [Test]
        public void Parse_InputWithOnlyPipeDelimiter_ReturnsParsedNumbers()
        {
            // Arrange
            string input = "1|2|3|4";

            // Act
            var result = _inputParserWithPipeDelimiter.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 2, 3, 4 }));
        }

        [Test]
        public void Parse_InputWithEmptyEntries_ReturnsNonEmptyNumbers()
        {
            // Arrange
            string input = "1||3";

            // Act
            var result = _inputParserWithPipeDelimiter.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 3 }));
        }

        [Test]
        public void Parse_InputWithFormatterApplied_ReturnsFormattedAndParsedNumbers()
        {
            // Arrange
            var mockFormatter = new Mock<IDelimiterFormatter>();
            mockFormatter.Setup(f => f.CanFormat(It.IsAny<string>())).Returns(true);
            mockFormatter.Setup(f => f.Format(It.IsAny<string>()))
                         .Returns((string input) => (input.Replace("|", ","), new[] { "," }));

            var parserWithFormatter = new InputParser("|", new[] { mockFormatter.Object });
            string input = "1|2|3";

            // Act
            var result = parserWithFormatter.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 2, 3 }));

            mockFormatter.Verify(f => f.CanFormat(input), Times.Once);
            mockFormatter.Verify(f => f.Format(input), Times.Once);
        }

        [Test]
        public void Parse_InputWithFormatterNotApplied_ReturnsUnformattedParsedNumbers()
        {
            // Arrange
            var mockFormatter = new Mock<IDelimiterFormatter>();
            mockFormatter.Setup(f => f.CanFormat(It.IsAny<string>())).Returns(false);

            var parserWithFormatter = new InputParser("|", new[] { mockFormatter.Object });
            string input = "1|2|3";

            // Act
            var result = parserWithFormatter.Parse(input);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 1, 2, 3 }));
            mockFormatter.Verify(f => f.CanFormat(input), Times.Once);
            mockFormatter.Verify(f => f.Format(It.IsAny<string>()), Times.Never);
        }
    }
}
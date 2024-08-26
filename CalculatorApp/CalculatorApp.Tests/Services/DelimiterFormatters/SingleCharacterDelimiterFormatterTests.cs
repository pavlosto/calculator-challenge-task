using CalculatorApp.Services.DelimiterFormatters;

namespace CalculatorApp.Tests.Services.DelimiterFormatters
{
    [TestFixture]
    public class SingleCharacterDelimiterFormatterTests
    {
        private SingleCharacterDelimiterFormatter _formatter;

        [SetUp]
        public void Setup()
        {
            _formatter = new SingleCharacterDelimiterFormatter();
        }

        [Test]
        public void CanFormat_ShouldReturnTrue_ForValidSingleCharacterDelimiterFormat()
        {
            // Arrange
            string input = "//#\\n1#2#3";

            // Act
            var result = _formatter.CanFormat(input);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void CanFormat_ShouldReturnFalse_ForInvalidSingleCharacterDelimiterFormat()
        {
            // Arrange
            string input = "//##\\n1#2#3"; // Invalid format (double character delimiter)

            // Act
            var result = _formatter.CanFormat(input);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void CanFormat_ShouldReturnFalse_WhenNoDelimiterDeclaration()
        {
            // Arrange
            string input = "1,2,3"; // No delimiter declaration

            // Act
            var result = _formatter.CanFormat(input);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void Format_ShouldExtractSharpDelimiterAndReturnFormattedString()
        {
            // Arrange
            string input = "//#\\n1#2#3";

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo("1#2#3"));
            Assert.That(delimiters, Is.EqualTo(new[] { "#" }));
        }

        [Test]
        public void Format_ShouldExtractPipeDelimiterAndReturnFormattedString()
        {
            // Arrange
            string input = "//|\\n1|2|3";

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo("1|2|3"));
            Assert.That(delimiters, Is.EqualTo(new[] { "|" }));
        }

        [Test]
        public void Format_ShouldExtractHyphenDelimiterAndReturnFormattedString()
        {
            // Arrange
            string input = "//-\\n1-2-3";

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo("1-2-3"));
            Assert.That(delimiters, Is.EqualTo(new[] { "-" }));
        }

        [Test]
        public void Format_ShouldReturnInputStringUnchanged_WhenNoValidDelimiterIsFound()
        {
            // Arrange
            string input = "1,2,3"; // No delimiter declaration

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo(input));
            Assert.That(delimiters, Is.Null);
        }

        [Test]
        public void Format_ShouldReturnNullDelimiter_WhenDelimiterFormatIsInvalid()
        {
            // Arrange
            string input = "//##\\n1#2#3"; // Invalid format (double character delimiter)

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo(input));
            Assert.That(delimiters, Is.Null);
        }
    }
}
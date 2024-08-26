using CalculatorApp.Services.DelimiterFormatters;

namespace CalculatorApp.Tests.Services.DelimiterFormatters
{
    [TestFixture]
    public class AnyLengthDelimiterFormatterTests
    {
        private AnyLengthDelimiterFormatter _formatter;

        [SetUp]
        public void Setup()
        {
            _formatter = new AnyLengthDelimiterFormatter();
        }

        [Test]
        public void CanFormat_ShouldReturnTrue_ForValidAnyLengthDelimiterFormat()
        {
            // Arrange
            string input = "//[***]\\n11***22***33";

            // Act
            var result = _formatter.CanFormat(input);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void CanFormat_ShouldReturnFalse_ForInvalidDelimiterFormat()
        {
            // Arrange
            string input = "//[***]11***22***33"; // Missing newline character

            // Act
            var result = _formatter.CanFormat(input);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void CanFormat_ShouldReturnFalse_WhenNoDelimiterDeclaration()
        {
            // Arrange
            string input = "11,22,33"; // No delimiter declaration

            // Act
            var result = _formatter.CanFormat(input);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void Format_ShouldExtractDelimiterAndReturnFormattedString()
        {
            // Arrange
            string input = "//[***]\\n11***22***33";

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo("11***22***33"));
            Assert.That(delimiters, Is.EqualTo(new[] { "***" }));
        }

        [Test]
        public void Format_ShouldReturnInputStringUnchanged_WhenNoValidDelimiterIsFound()
        {
            // Arrange
            string input = "11,22,33"; // No delimiter declaration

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
            string input = "//[***]11***22***33"; // Missing newline character

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo(input));
            Assert.That(delimiters, Is.Null);
        }
    }
}

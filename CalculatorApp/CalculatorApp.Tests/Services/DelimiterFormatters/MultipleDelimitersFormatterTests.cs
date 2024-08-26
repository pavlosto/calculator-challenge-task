using CalculatorApp.Services.DelimiterFormatters;
using NUnit.Framework.Legacy;

namespace CalculatorApp.Tests.Services.DelimiterFormatters
{
    [TestFixture]
    public class MultipleDelimitersFormatterTests
    {
        private MultipleDelimitersFormatter _formatter;

        [SetUp]
        public void Setup()
        {
            _formatter = new MultipleDelimitersFormatter();
        }

        [Test]
        public void CanFormat_ShouldReturnTrue_ForValidMultipleDelimiters()
        {
            // Arrange
            string input = "//[*][!!][r9r]\\n11r9r22*hh*33!!44";

            // Act
            bool result = _formatter.CanFormat(input);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void CanFormat_ShouldReturnFalse_ForInvalidFormat_MissingNewline()
        {
            // Arrange
            string input = "//[*][!!][r9r]11r9r22*hh*33!!44"; // Missing newline character

            // Act
            bool result = _formatter.CanFormat(input);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void CanFormat_ShouldReturnFalse_ForInvalidFormat_IncorrectBrackets()
        {
            // Arrange
            string input = "//[*][!!][r9r\\n11r9r22*hh*33!!44"; // Missing closing bracket

            // Act
            bool result = _formatter.CanFormat(input);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void Format_ShouldExtractMultipleDelimiters_Correctly()
        {
            // Arrange
            string input = "//[*][!!][r9r]\\n11r9r22*hh*33!!44";

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo("11r9r22*hh*33!!44"));
            CollectionAssert.AreEqual(new[] { "*", "!!", "r9r" }, delimiters);
        }

        [Test]
        public void Format_ShouldReturnInputUnchanged_WhenNoMatch()
        {
            // Arrange
            string input = "11,22,33";

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo("11,22,33"));
            Assert.That(delimiters, Is.Null);
        }

        [Test]
        public void Format_ShouldHandleSingleDelimiter_Correctly()
        {
            // Arrange
            string input = "//[***]\\n11***22***33";

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo("11***22***33"));
            CollectionAssert.AreEqual(new[] { "***" }, delimiters);
        }

        [Test]
        public void Format_ShouldHandleDelimitersWithSpecialCharacters()
        {
            // Arrange
            string input = "//[$$][**][%%]\\n1$$2**3%%4";

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo("1$$2**3%%4"));
            CollectionAssert.AreEqual(new[] { "$$", "**", "%%" }, delimiters);
        }

        [Test]
        public void Format_ShouldHandleEmptyDelimitersArray_WhenNoDelimitersFound()
        {
            // Arrange
            string input = "//[]\\n123";

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo("123"));
            CollectionAssert.AreEqual(new[] { "" }, delimiters);
        }

        [Test]
        public void Format_ShouldHandleMultipleDelimiters_OfDifferentLengths()
        {
            // Arrange
            string input = "//[a][bbb][ccc]\\n1a2bbb3ccc4";

            // Act
            var (formattedString, delimiters) = _formatter.Format(input);

            // Assert
            Assert.That(formattedString, Is.EqualTo("1a2bbb3ccc4"));
            CollectionAssert.AreEqual(new[] { "a", "bbb", "ccc" }, delimiters);
        }
    }
}
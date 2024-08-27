using CalculatorApp.Services.Enums;
using CalculatorApp.Services;

namespace CalculatorApp.Tests.Services
{
    [TestFixture]
    public class FormulaBuilderTests
    {
        private IFormulaBuilder _formulaBuilder;

        [SetUp]
        public void SetUp()
        {
            _formulaBuilder = new FormulaBuilder();
        }

        [Test]
        public void GetFormula_WithNullNumbers_ReturnsNull()
        {
            // Arrange
            int[] numbers = null;
            int result = 0;
            var operation = Operation.Add;

            // Act
            var formula = _formulaBuilder.GetFormula(numbers, result, operation);

            // Assert
            Assert.That(formula, Is.Null);
        }

        [Test]
        public void GetFormula_WithEmptyArray_ReturnsNull()
        {
            // Arrange
            int[] numbers = new int[] { };
            int result = 0;
            var operation = Operation.Add;

            // Act
            var formula = _formulaBuilder.GetFormula(numbers, result, operation);

            // Assert
            Assert.That(formula, Is.Null);
        }

        [Test]
        public void GetFormula_WithValidNumbersAndAddOperation_ReturnsCorrectFormula()
        {
            // Arrange
            int[] numbers = new[] { 1, 2, 3 };
            int result = 6;
            var operation = Operation.Add;
            var expectedFormula = "1 + 2 + 3 = 6";

            // Act
            var formula = _formulaBuilder.GetFormula(numbers, result, operation);

            // Assert
            Assert.That(formula, Is.EqualTo(expectedFormula));
        }

        [Test]
        public void GetFormula_WithSingleNumber_ReturnsNumberEqualsResult()
        {
            // Arrange
            int[] numbers = new[] { 7 };
            int result = 7;
            var operation = Operation.Add;
            var expectedFormula = "7 = 7";

            // Act
            var formula = _formulaBuilder.GetFormula(numbers, result, operation);

            // Assert
            Assert.That(formula, Is.EqualTo(expectedFormula));
        }
    }
}
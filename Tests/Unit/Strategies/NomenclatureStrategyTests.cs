using DataAnonymization.Application.Strategies;
using DataAnonymization.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DataAnonymization.Tests.Unit.Strategies
{
    /// <summary>
    /// Unit тесты для NomenclatureStrategy
    /// </summary>
    public class NomenclatureStrategyTests
    {
        private readonly NomenclatureStrategy strategy;

        public NomenclatureStrategyTests()
        {
            strategy = new NomenclatureStrategy();
        }

        [Fact]
        public void Type_ShouldReturnNomenclature()
        {
            // Assert
            strategy.Type.Should().Be(AnonymizationType.Nomenclature);
        }

        [Fact]
        public void Anonymize_ShouldReturnNomenclatureWithCode()
        {
            // Arrange
            string originalValue = "Товар (123)";

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
            result.Should().MatchRegex(@".+\s\(\d{3}\)$",
                "формат: название + пробел + (код из 3 цифр)");
        }

        [Fact]
        public void Anonymize_ShouldGenerateCodeBetween100And999()
        {
            // Arrange
            string originalValue = "Product";
            var codes = new List<int>();

            // Act
            for (int i = 0; i < 50; i++)
            {
                string result = strategy.Anonymize(originalValue + i);
                string codePart = result.Split('(')[1].TrimEnd(')');
                int code = int.Parse(codePart);
                codes.Add(code);
                Thread.Sleep(1);
            }

            // Assert
            codes.Should().AllSatisfy(c => c.Should().BeInRange(100, 999));
            codes.Distinct().Count().Should().BeGreaterThan(40,
                "большинство кодов должны быть уникальными");
        }

        [Fact]
        public void Anonymize_ShouldGenerateValidProductName()
        {
            // Arrange
            string originalValue = "Старая номенклатура";

            // Act
            string result = strategy.Anonymize(originalValue);
            string productName = result.Split(" (")[0];

            // Assert
            productName.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public void Anonymize_ShouldGenerateUniqueValues()
        {
            // Arrange
            var values = new List<string>();

            // Act
            for (int i = 0; i < 100; i++)
            {
                string result = strategy.Anonymize($"Item_{i}");
                values.Add(result);
                Thread.Sleep(2);
            }

            // Assert
            values.Distinct().Count().Should().BeGreaterThan(90,
                "почти все значения должны быть уникальными");
        }

        [Fact]
        public void Anonymize_ShouldHandleEmptyString()
        {
            // Arrange
            string originalValue = string.Empty;

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
            result.Should().MatchRegex(@".+\s\(\d{3}\)$");
        }

        [Theory]
        [InlineData("Товар 1")]
        [InlineData("Product ABC")]
        [InlineData("Номенклатура (999)")]
        public void Anonymize_ShouldWorkWithDifferentInputFormats(string originalValue)
        {
            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
            result.Should().Contain("(");
            result.Should().Contain(")");
        }
    }
}
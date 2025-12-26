using DataAnonymization.Application.Strategies;
using DataAnonymization.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DataAnonymization.Tests.Unit.Strategies
{
    /// <summary>
    /// Unit тесты для FixedAssetStrategy
    /// </summary>
    public class FixedAssetStrategyTests
    {
        private readonly FixedAssetStrategy strategy;

        public FixedAssetStrategyTests()
        {
            strategy = new FixedAssetStrategy();
        }

        [Fact]
        public void Type_ShouldReturnFixedAsset()
        {
            // Assert
            strategy.Type.Should().Be(AnonymizationType.FixedAsset);
        }

        [Fact]
        public void Anonymize_ShouldReturnAssetWithInventoryNumber()
        {
            // Arrange
            string originalValue = "Компьютер Dell с ИН 12345";

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
            result.Should().Contain("с ИН", "должен содержать 'с ИН'");
            result.Should().MatchRegex(@".+\sс\sИН\s\d{5}$",
                "формат: название + ' с ИН ' + 5 цифр");
        }

        [Fact]
        public void Anonymize_ShouldGenerateInventoryNumberBetween10000And99999()
        {
            // Arrange
            string originalValue = "Asset";
            var inventoryNumbers = new List<int>();

            // Act
            for (int i = 0; i < 50; i++)
            {
                string result = strategy.Anonymize(originalValue + i);
                string numberPart = result.Split("с ИН ")[1];
                int inventoryNumber = int.Parse(numberPart);
                inventoryNumbers.Add(inventoryNumber);
                Thread.Sleep(1);
            }

            // Assert
            inventoryNumbers.Should().AllSatisfy(n =>
                n.Should().BeInRange(10000, 99999));
            inventoryNumbers.Distinct().Count().Should().BeGreaterThan(40,
                "большинство номеров должны быть уникальными");
        }

        [Fact]
        public void Anonymize_ShouldGenerateValidProductName()
        {
            // Arrange
            string originalValue = "Старое оборудование";

            // Act
            string result = strategy.Anonymize(originalValue);
            string productName = result.Split(" с ИН ")[0];

            // Assert
            productName.Should().NotBeNullOrWhiteSpace();
            productName.Length.Should().BeGreaterThan(0);
        }

        [Fact]
        public void Anonymize_ShouldGenerateUniqueValues()
        {
            // Arrange
            var values = new List<string>();

            // Act
            for (int i = 0; i < 100; i++)
            {
                string result = strategy.Anonymize($"Asset_{i}");
                values.Add(result);
                Thread.Sleep(2);
            }

            // Assert
            values.Distinct().Count().Should().BeGreaterThan(90,
                "почти все значения должны быть уникальными");
        }

        [Theory]
        [InlineData("")]
        [InlineData("Принтер")]
        [InlineData("Equipment 123")]
        public void Anonymize_ShouldHandleVariousInputs(string originalValue)
        {
            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
            result.Should().Contain("с ИН");
        }
    }
}
using DataAnonymization.Application.Strategies;
using FluentAssertions;
using Xunit;

namespace DataAnonymization.Tests.Unit.Strategies
{
    /// <summary>
    /// Unit тесты для BankAccountStrategy
    /// Проверяем корректность генерации IBAN и уникальность значений
    /// </summary>
    public class BankAccountStrategyTests
    {
        private readonly BankAccountStrategy strategy;

        public BankAccountStrategyTests()
        {
            strategy = new BankAccountStrategy();
        }

        [Fact]
        public void Anonymize_ShouldGenerateValidIBAN()
        {
            // Arrange
            string originalValue = "KZ123456789012345678";

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().StartWith("KZ");
            result.Should().HaveLength(20); // KZ + 18 цифр
            result.Should().MatchRegex(@"^KZ\d{18}$");
        }

        [Fact]
        public void Anonymize_ShouldGenerateUniqueValues_ForDifferentInputs()
        {
            // Arrange
            var values = new List<string>();
            int count = 100;

            // Act
            for (int i = 0; i < count; i++)
            {
                string originalValue = $"ORIGINAL_IBAN_{i}";
                string anonymized = strategy.Anonymize(originalValue);
                values.Add(anonymized);

                // Добавляем задержку для уникальности seed (как в реальном коде)
                Thread.Sleep(2);
            }

            // Assert
            values.Should().OnlyHaveUniqueItems("каждый IBAN должен быть уникальным");
        }

        [Fact]
        public void Anonymize_ShouldGenerateDifferentValues_ForSameInputWithDelay()
        {
            // Arrange
            string originalValue = "SAME_VALUE";

            // Act
            string result1 = strategy.Anonymize(originalValue);
            Thread.Sleep(5); // Задержка для изменения seed
            string result2 = strategy.Anonymize(originalValue);

            // Assert
            result1.Should().NotBe(result2, "значения должны отличаться из-за разного времени генерации");
        }

        [Fact]
        public void Anonymize_ShouldHandleEmptyString()
        {
            // Arrange
            string originalValue = string.Empty;

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().StartWith("KZ");
            result.Should().HaveLength(20);
        }

        [Theory]
        [InlineData("KZ111111111111111111")]
        [InlineData("KZ999999999999999999")]
        [InlineData("KZ000000000000000000")]
        public void Anonymize_ShouldGenerateValidFormat_ForVariousInputs(string originalValue)
        {
            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().StartWith("KZ");
            result.Should().HaveLength(20);
            result.Should().MatchRegex(@"^KZ\d{18}$");
        }
    }
}
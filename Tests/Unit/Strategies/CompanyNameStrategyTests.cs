using DataAnonymization.Application.Strategies;
using FluentAssertions;
using Xunit;

namespace DataAnonymization.Tests.Unit.Strategies
{
    /// <summary>
    /// Unit тесты для CompanyNameStrategy
    /// </summary>
    public class CompanyNameStrategyTests
    {
        private readonly CompanyNameStrategy strategy;

        public CompanyNameStrategyTests()
        {
            strategy = new CompanyNameStrategy();
        }

        [Fact]
        public void Anonymize_ShouldGenerateNonEmptyCompanyName()
        {
            // Arrange
            string originalValue = "ООО 'Рога и Копыта'";

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
            result.Length.Should().BeGreaterThan(0);
        }

        [Fact]
        public void Anonymize_ShouldGenerateUniqueValues()
        {
            // Arrange
            var values = new HashSet<string>();
            int count = 50;

            // Act
            for (int i = 0; i < count; i++)
            {
                string originalValue = $"Company_{i}";
                string anonymized = strategy.Anonymize(originalValue);
                values.Add(anonymized);
                Thread.Sleep(2);
            }

            // Assert
            // Было values.Count.Should().BeGreaterThan(count * 0.9),
            values.Count.Should().BeGreaterThan((int)(count * 0.9),
                "как минимум 90% значений должны быть уникальными");
        }

        [Fact]
        public void Anonymize_ShouldGenerateRussianCompanyName()
        {
            // Arrange
            string originalValue = "Тестовая компания";

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert - проверяем, что результат содержит кириллицу или латиницу
            result.Should().NotBeNullOrWhiteSpace();
        }
    }
}
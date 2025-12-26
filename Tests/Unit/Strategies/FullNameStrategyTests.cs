using DataAnonymization.Application.Strategies;
using FluentAssertions;
using Xunit;

namespace DataAnonymization.Tests.Unit.Strategies
{
    /// <summary>
    /// Unit тесты для FullNameStrategy
    /// </summary>
    public class FullNameStrategyTests
    {
        private readonly FullNameStrategy strategy;

        public FullNameStrategyTests()
        {
            strategy = new FullNameStrategy();
        }

        [Fact]
        public void Anonymize_ShouldGenerateFullName()
        {
            // Arrange
            string originalValue = "Иванов Иван Иванович";

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
            result.Should().Contain(" ", "полное имя должно содержать пробелы");
        }

        [Fact]
        public void Anonymize_ShouldGenerateUniqueNames()
        {
            // Arrange
            var names = new List<string>();
            int count = 100;

            // Act
            for (int i = 0; i < count; i++)
            {
                string originalValue = $"Person_{i}";
                string anonymized = strategy.Anonymize(originalValue);
                names.Add(anonymized);
                Thread.Sleep(2);
            }

            // Assert
            names.Distinct().Count().Should().BeGreaterThan((int)(count * 0.9),
                "как минимум 90% имен должны быть уникальными");
        }

        [Fact]
        public void Anonymize_ShouldHandleMultipleCalls()
        {
            // Arrange
            string originalValue = "Test Name";

            // Act & Assert - не должно быть исключений
            for (int i = 0; i < 10; i++)
            {
                string result = strategy.Anonymize(originalValue);
                result.Should().NotBeNullOrWhiteSpace();
                Thread.Sleep(1);
            }
        }
    }
}
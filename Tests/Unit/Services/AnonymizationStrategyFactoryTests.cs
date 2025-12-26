using DataAnonymization.Application.Interfaces;
using DataAnonymization.Application.Services;
using DataAnonymization.Application.Strategies;
using DataAnonymization.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DataAnonymization.Tests.Unit.Services
{
    /// <summary>
    /// Unit тесты для AnonymizationStrategyFactory
    /// Проверяем корректность работы фабрики стратегий
    /// </summary>
    public class AnonymizationStrategyFactoryTests
    {
        private readonly AnonymizationStrategyFactory factory;
        private readonly List<IAnonymizationStrategy> strategies;

        public AnonymizationStrategyFactoryTests()
        {
            // Создаем все стратегии
            strategies = new List<IAnonymizationStrategy>
            {
                new BankAccountStrategy(),
                new CompanyNameStrategy(),
                new NomenclatureStrategy(),
                new ConstructionProjectStrategy(),
                new FixedAssetStrategy(),
                new DivisionStrategy(),
                new FullNameStrategy(),
                new WarehouseStrategy()
            };

            factory = new AnonymizationStrategyFactory(strategies);
        }

        [Fact]
        public void Constructor_ShouldAcceptStrategiesList()
        {
            // Act & Assert - не должно быть исключений
            var testFactory = new AnonymizationStrategyFactory(strategies);
            testFactory.Should().NotBeNull();
        }

        [Theory]
        [InlineData(AnonymizationType.BankAccount)]
        [InlineData(AnonymizationType.CompanyName)]
        [InlineData(AnonymizationType.Nomenclature)]
        [InlineData(AnonymizationType.ConstructionProject)]
        [InlineData(AnonymizationType.FixedAsset)]
        [InlineData(AnonymizationType.Division)]
        [InlineData(AnonymizationType.FullName)]
        [InlineData(AnonymizationType.Warehouse)]
        public void GetStrategy_ShouldReturnCorrectStrategy_ForEachType(AnonymizationType type)
        {
            // Act
            var strategy = factory.GetStrategy(type);

            // Assert
            strategy.Should().NotBeNull();
            strategy.Type.Should().Be(type);
        }

        [Fact]
        public void GetStrategy_ShouldReturnBankAccountStrategy()
        {
            // Act
            var strategy = factory.GetStrategy(AnonymizationType.BankAccount);

            // Assert
            strategy.Should().BeOfType<BankAccountStrategy>();
        }

        [Fact]
        public void GetStrategy_ShouldReturnCompanyNameStrategy()
        {
            // Act
            var strategy = factory.GetStrategy(AnonymizationType.CompanyName);

            // Assert
            strategy.Should().BeOfType<CompanyNameStrategy>();
        }

        [Fact]
        public void GetStrategy_ShouldReturnNomenclatureStrategy()
        {
            // Act
            var strategy = factory.GetStrategy(AnonymizationType.Nomenclature);

            // Assert
            strategy.Should().BeOfType<NomenclatureStrategy>();
        }

        [Fact]
        public void GetStrategy_ShouldReturnConstructionProjectStrategy()
        {
            // Act
            var strategy = factory.GetStrategy(AnonymizationType.ConstructionProject);

            // Assert
            strategy.Should().BeOfType<ConstructionProjectStrategy>();
        }

        [Fact]
        public void GetStrategy_ShouldReturnFixedAssetStrategy()
        {
            // Act
            var strategy = factory.GetStrategy(AnonymizationType.FixedAsset);

            // Assert
            strategy.Should().BeOfType<FixedAssetStrategy>();
        }

        [Fact]
        public void GetStrategy_ShouldReturnDivisionStrategy()
        {
            // Act
            var strategy = factory.GetStrategy(AnonymizationType.Division);

            // Assert
            strategy.Should().BeOfType<DivisionStrategy>();
        }

        [Fact]
        public void GetStrategy_ShouldReturnFullNameStrategy()
        {
            // Act
            var strategy = factory.GetStrategy(AnonymizationType.FullName);

            // Assert
            strategy.Should().BeOfType<FullNameStrategy>();
        }

        [Fact]
        public void GetStrategy_ShouldReturnWarehouseStrategy()
        {
            // Act
            var strategy = factory.GetStrategy(AnonymizationType.Warehouse);

            // Assert
            strategy.Should().BeOfType<WarehouseStrategy>();
        }

        [Fact]
        public void GetStrategy_ShouldThrowException_ForUnknownType()
        {
            // Arrange
            var unknownType = (AnonymizationType)999;

            // Act
            Action act = () => factory.GetStrategy(unknownType);

            // Assert
            act.Should().Throw<InvalidOperationException>()
                .WithMessage("*не найдена*");
        }

        [Fact]
        public void GetStrategy_ShouldReturnSameInstance_WhenCalledMultipleTimes()
        {
            // Act
            var strategy1 = factory.GetStrategy(AnonymizationType.BankAccount);
            var strategy2 = factory.GetStrategy(AnonymizationType.BankAccount);

            // Assert
            strategy1.Should().BeSameAs(strategy2,
                "фабрика должна возвращать тот же экземпляр стратегии");
        }

        [Fact]
        public void GetStrategy_ShouldWorkWithEmptyStrategiesList()
        {
            // Arrange
            var emptyFactory = new AnonymizationStrategyFactory(new List<IAnonymizationStrategy>());

            // Act
            Action act = () => emptyFactory.GetStrategy(AnonymizationType.BankAccount);

            // Assert
            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void Factory_ShouldHandleAllEnumValues()
        {
            // Arrange
            var allTypes = Enum.GetValues<AnonymizationType>();

            // Act & Assert
            foreach (var type in allTypes)
            {
                var strategy = factory.GetStrategy(type);
                strategy.Should().NotBeNull($"стратегия для {type} должна существовать");
                strategy.Type.Should().Be(type);
            }
        }
    }
}
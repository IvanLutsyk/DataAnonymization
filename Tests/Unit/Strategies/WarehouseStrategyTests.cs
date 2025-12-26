using DataAnonymization.Application.Strategies;
using DataAnonymization.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DataAnonymization.Tests.Unit.Strategies
{
    /// <summary>
    /// Unit тесты для WarehouseStrategy
    /// </summary>
    public class WarehouseStrategyTests
    {
        private readonly WarehouseStrategy strategy;

        public WarehouseStrategyTests()
        {
            strategy = new WarehouseStrategy();
        }

        [Fact]
        public void Type_ShouldReturnWarehouse()
        {
            // Assert
            strategy.Type.Should().Be(AnonymizationType.Warehouse);
        }

        [Fact]
        public void Anonymize_ShouldReturnValidWarehouseType()
        {
            // Arrange
            string originalValue = "Склад №1";
            var validWarehouses = new List<string>
            {
                "Центральный склад", "Региональный склад",
        "Логистический центр", "Склад готовой продукции", "Склад сырья", "Холодильный склад", "Склад замороженных продуктов",
        "Оптовый склад", "Розничный склад", "Автоматизированный склад", "Склад запчастей", "Склад строительных материалов",
        "Фармацевтический склад", "Склад медицинских товаров", "Склад электроники", "Склад бытовой техники", "Склад одежды",
        "Склад обуви", "Склад мебели", "Склад автозапчастей", "Склад химических веществ", "Склад опасных грузов", "Таможенный склад",
        "Бондовый склад", "Склад временного хранения", "Распределительный центр", "Кросс-докинговый склад", "Склад консолидации",
        "Склад децентрализованный", "Склад сезонных товаров", "Склад импортных товаров", "Склад экспортных товаров",
        "Склад пищевых продуктов", "Склад напитков", "Склад алкогольной продукции", "Склад табачных изделий", "Склад косметики",
        "Склад парфюмерии", "Склад игрушек", "Склад спортивных товаров", "Склад инструментов", "Склад оборудования", "Склад машин",
        "Склад сельскохозяйственной продукции", "Склад зерна", "Склад удобрений", "Склад семян", "Склад животных кормов",
        "Склад ветеринарных препаратов", "Склад канцелярских товаров", "Склад офисной мебели", "Склад компьютерной техники",
        "Склад периферийных устройств", "Склад программного обеспечения", "Склад книг", "Склад журналов", "Склад газет",
        "Склад аудио-видео продукции", "Склад музыкальных инструментов", "Склад художественных материалов", "Склад ювелирных изделий",
        "Склад часов", "Склад аксессуаров", "Склад сумок", "Склад багажа", "Склад туристического снаряжения", "Склад садового инвентаря",
        "Склад для дома и сада", "Склад бытовой химии", "Склад моющих средств", "Склад дезинфицирующих средств", "Склад промышленных товаров",
        "Склад металлопроката", "Склад труб", "Склад кабелей", "Склад электротехники", "Склад сантехники", "Склад отопительного оборудования",
        "Склад вентиляционного оборудования", "Склад кондиционирования", "Склад энергетического оборудования", "Склад солнечных панелей",
        "Склад ветрогенераторов", "Склад аккумуляторов", "Склад топлива", "Склад нефтепродуктов", "Склад газа", "Склад угля", "Склад древесины",
        "Склад пиломатериалов", "Склад мебели для офиса", "Склад архивных документов", "Склад цифровых носителей",
        "Склад серверного оборудования", "Склад сетевого оборудования", "Склад телекоммуникаций", "Склад радиосвязи",
        "Склад спутникового оборудования", "Склад военной продукции", "Склад гражданской обороны", "Склад чрезвычайных ситуаций"
            };

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            validWarehouses.Should().Contain(result,
                "результат должен быть одним из предопределенных типов складов");
        }

        [Fact]
        public void Anonymize_ShouldGenerateUniqueValues_ForDifferentInputs()
        {
            // Arrange
            var values = new List<string>();

            // Act
            for (int i = 0; i < 50; i++)
            {
                string result = strategy.Anonymize($"Warehouse_{i}");
                values.Add(result);
                Thread.Sleep(2);
            }

            // Assert
            values.Distinct().Count().Should().BeGreaterThan(5,
                "должно быть несколько разных типов складов");
        }

        [Fact]
        public void Anonymize_ShouldReturnNonEmptyString()
        {
            // Arrange
            string originalValue = "Test Warehouse";

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public void Anonymize_ShouldHandleEmptyInput()
        {
            // Arrange
            string originalValue = string.Empty;

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public void Anonymize_ShouldGenerateDifferentValues_WithTimeDelay()
        {
            // Arrange
            string originalValue = "Same Warehouse";
            var results = new HashSet<string>();

            // Act
            for (int i = 0; i < 30; i++)
            {
                results.Add(strategy.Anonymize(originalValue));
                Thread.Sleep(5);
            }

            // Assert
            results.Count.Should().BeGreaterThan(1,
                "с задержкой должны генерироваться разные значения");
        }

        [Theory]
        [InlineData("Центральный")]
        [InlineData("Склад 123")]
        [InlineData("Warehouse A")]
        public void Anonymize_ShouldWorkWithVariousInputs(string originalValue)
        {
            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
            result.Should().Match<string>(r => r.Contains("склад", StringComparison.OrdinalIgnoreCase) 
            || r.Contains("центр", StringComparison.OrdinalIgnoreCase));
        }
    }
}
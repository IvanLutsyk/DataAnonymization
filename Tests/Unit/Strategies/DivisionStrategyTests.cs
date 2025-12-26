using DataAnonymization.Application.Strategies;
using DataAnonymization.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DataAnonymization.Tests.Unit.Strategies
{
    /// <summary>
    /// Unit тесты для DivisionStrategy
    /// </summary>
    public class DivisionStrategyTests
    {
        private readonly DivisionStrategy strategy;

        public DivisionStrategyTests()
        {
            strategy = new DivisionStrategy();
        }

        [Fact]
        public void Type_ShouldReturnDivision()
        {
            // Assert
            strategy.Type.Should().Be(AnonymizationType.Division);
        }

        [Fact]
        public void Anonymize_ShouldReturnDivisionWithNumber()
        {
            // Arrange
            string originalValue = "IT отдел 5";

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
            result.Should().MatchRegex(@".+\s\d$", "должно быть название + пробел + цифра");
        }

        [Fact]
        public void Anonymize_ShouldGenerateNumberBetween0And9()
        {
            // Arrange
            string originalValue = "Test Division";
            var numbers = new HashSet<int>();

            // Act
            for (int i = 0; i < 100; i++)
            {
                string result = strategy.Anonymize(originalValue + i);
                string lastChar = result.Last().ToString();
                int number = int.Parse(lastChar);
                numbers.Add(number);
                Thread.Sleep(1);
            }

            // Assert
            numbers.Should().AllSatisfy(n => n.Should().BeInRange(0, 9));
            numbers.Count.Should().BeGreaterThan(5, "должно быть несколько разных номеров");
        }

        [Fact]
        public void Anonymize_ShouldReturnValidDivisionName()
        {
            // Arrange
            string originalValue = "Старое подразделение";
            var validDivisions = new List<string>
            {
                "Департамент кадров (Human Resources)", "Финансовый департамент",
        "Маркетинговый департамент", "Отдел продаж", "IT-департамент", "Департамент операций", "Юридический департамент",
        "Департамент закупок", "Логистический департамент", "Департамент исследований и разработок (R&D)", "Отдел качества",
        "Департамент клиентского обслуживания", "Производственный департамент", "Департамент безопасности",
        "Отдел корпоративных коммуникаций", "Департамент стратегии", "Финансово-аналитический отдел",
        "Департамент цифровой трансформации", "Отдел управления проектами", "Департамент по работе с поставщиками",
        "Отдел брендинга", "Департамент compliance (соответствия нормам)", "IT-поддержки отдел", "Департамент инноваций",
        "Отдел обучения и развития", "Департамент устойчивого развития", "Финансового контроля отдел", "Департамент рекламы",
        "Департамент риск-менеджмента", "Отдел данных и аналитики", "Департамент корпоративной социальной ответственности (CSR)",
        "IT-безопасности отдел", "Департамент продукта", "Отдел международных отношений", "Департамент инженерии",
        "Финансового планирования отдел", "Департамент контент-маркетинга", "Отдел логистики и распределения",
        "Департамент патентов и интеллектуальной собственности", "Отдел кадрового администрирования", "Департамент цифрового маркетинга",
        "IT-разработки отдел", "Департамент экологической безопасности", "Отдел стратегического планирования",
        "Департамент по работе с инвесторами", "Финансовой отчетности отдел", "Департамент SMM (социальных сетей)",
        "Отдел управления цепочками поставок", "Департамент внутреннего аудита", "Отдел талантов", "Департамент партнерств",
        "IT-инфраструктуры отдел", "Департамент дизайна", "Отдел операционной эффективности", "Департамент юридической поддержки",
        "Финансовых операций отдел", "Департамент email-маркетинга", "Отдел складского хозяйства", "Департамент инновационных технологий",
        "Отдел компенсаций и льгот", "Департамент бренд-менеджмента", "IT-тестирования отдел", "Департамент здоровья и безопасности",
        "Отдел бизнес-развития", "Департамент контрактного права", "Финансового моделирования отдел",
        "Департамент PR (связей с общественностью)", "Отдел транспортной логистики",
        "Департамент биотехнологий (для специализированных компаний)", "Отдел разнообразия и инклюзии",
        "Департамент глобального маркетинга", "IT-архитектуры отдел", "Департамент устойчивой энергетики", "Отдел управления изменениями",
        "Департамент антимонопольного права", "Финансовых инвестиций отдел", "Департамент видео-маркетинга", "Отдел управления активами",
        "Департамент робототехники", "Отдел корпоративной культуры", "Департамент аффинитет-маркетинга", "IT-девопс отдел",
        "Департамент пожарной безопасности", "Отдел рыночных исследований", "Департамент налогового планирования",
        "Финансового прогнозирования отдел", "Департамент инфлюенсер-маркетинга", "Отдел таможенного оформления",
        "Департамент квантовых вычислений (для high-tech)", "Отдел лидерства и коучинга", "Департамент локального маркетинга",
        "IT-cloud отдел", "Департамент этической compliance", "Отдел операционного анализа", "Департамент интеллектуального права",
        "Финансового трейдинга отдел", "Департамент SEO (поисковой оптимизации)", "Департамент искусственного интеллекта"
            };

            // Act
            string result = strategy.Anonymize(originalValue);
            string divisionName = result.Substring(0, result.LastIndexOf(' '));

            // Assert
            validDivisions.Should().Contain(divisionName);
        }

        [Fact]
        public void Anonymize_ShouldGenerateUniqueValues()
        {
            // Arrange
            var values = new List<string>();

            // Act
            for (int i = 0; i < 50; i++)
            {
                string result = strategy.Anonymize($"Division_{i}");
                values.Add(result);
                Thread.Sleep(2);
            }

            // Assert
            values.Distinct().Count().Should().BeGreaterThan(10,
                "должно быть много уникальных комбинаций");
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
            result.Should().MatchRegex(@".+\s\d$");
        }
    }
}
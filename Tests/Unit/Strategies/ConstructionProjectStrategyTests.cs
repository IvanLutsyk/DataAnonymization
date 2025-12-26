using DataAnonymization.Application.Strategies;
using DataAnonymization.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DataAnonymization.Tests.Unit.Strategies
{
    /// <summary>
    /// Unit тесты для ConstructionProjectStrategy
    /// Проверяем генерацию названий строительных объектов
    /// </summary>
    public class ConstructionProjectStrategyTests
    {
        private readonly ConstructionProjectStrategy strategy;

        public ConstructionProjectStrategyTests()
        {
            strategy = new ConstructionProjectStrategy();
        }

        [Fact]
        public void Type_ShouldReturnConstructionProject()
        {
            // Assert
            strategy.Type.Should().Be(AnonymizationType.ConstructionProject);
        }

        [Fact]
        public void Anonymize_ShouldReturnNonEmptyString()
        {
            // Arrange
            string originalValue = "Жилой комплекс 'Sunrise'";

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public void Anonymize_ShouldReturnValidConstructionProjectType()
        {
            // Arrange
            string originalValue = "Старый проект";
            var validTypes = new List<string>
            {
                "Жилой дом", "Многоквартирный жилой комплекс",
        "Коттедж", "Таунхаус", "Вилла", "Офисное здание", "Бизнес-центр", "Торговый центр", "Супермаркет", "Магазин", "Ресторан",
        "Кафе", "Гостиница", "Отель", "Хостел", "Школа", "Детский сад", "Университет", "Больница", "Клиника", "Стадион",
        "Спортивный комплекс", "Бассейн", "Театр", "Кинотеатр", "Музей", "Библиотека", "Парк", "Сквер", "Площадь", "Мост", "Туннель",
        "Дорога", "Автомагистраль", "Железнодорожный вокзал", "Аэропорт", "Порт", "Гавань", "Завод", "Фабрика", "Склад",
        "Логистический центр", "Нефтяная вышка", "Газопровод", "Электростанция", "Ветряная турбина", "Солнечная ферма",
        "Гидроэлектростанция", "Дамба", "Плотина", "Канал", "Акведук", "Метрополитен", "Трамвайная линия", "Железнодорожный путь",
        "Автобусный терминал", "Парковка", "Гараж", "Многоуровневая стоянка", "Церковь", "Храм", "Мечеть", "Синагога",
        "Монастырь", "Мавзолей", "Памятник", "Скульптура", "Фонтан", "Арка", "Башня", "Небоскрёб", "Маяк", "Замок", "Крепость",
        "Дворец", "Резиденция", "Административное здание", "Правительственный комплекс", "Суд", "Полицейский участок",
        "Пожарная станция", "Стадион для футбола", "Хоккейная арена", "Теннисный корт", "Гольф-поле", "Лыжный курорт", "Аквапарк",
        "Зоопарк", "Ботанический сад", "Оранжерея", "Ферма", "Теплица", "Винодельня", "Пивоварня", "Мельница", "Силос", "Элеватор",
        "Рыбная ферма", "Птицефабрика", "Мост через реку", "Виадук"
            };

            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            validTypes.Should().Contain(result, "результат должен быть одним из предопределенных типов");
        }

        [Fact]
        public void Anonymize_ShouldGenerateUniqueValues_ForDifferentInputs()
        {
            // Arrange
            var values = new List<string>();
            int count = 50;

            // Act
            for (int i = 0; i < count; i++)
            {
                string originalValue = $"Project_{i}";
                string anonymized = strategy.Anonymize(originalValue);
                values.Add(anonymized);
                Thread.Sleep(2);
            }

            // Assert
            values.Distinct().Count().Should().BeGreaterThan(5,
                "должно быть несколько разных типов проектов");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("Тестовый проект")]
        [InlineData("Project 123")]
        public void Anonymize_ShouldHandleVariousInputs(string originalValue)
        {
            // Act
            string result = strategy.Anonymize(originalValue);

            // Assert
            result.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public void Anonymize_ShouldGenerateDifferentValues_WithTimeDelay()
        {
            // Arrange
            string originalValue = "Same Project";
            var results = new List<string>();

            // Act
            for (int i = 0; i < 20; i++)
            {
                results.Add(strategy.Anonymize(originalValue));
                Thread.Sleep(5);
            }

            // Assert
            results.Distinct().Count().Should().BeGreaterThan(1,
                "с задержкой должны генерироваться разные значения");
        }
    }
}
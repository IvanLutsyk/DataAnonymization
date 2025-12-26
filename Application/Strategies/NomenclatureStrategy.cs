using Bogus;
using DataAnonymization.Application.Interfaces;
using DataAnonymization.Domain.Enums;

namespace DataAnonymization.Application.Strategies
{
    /// <summary>
    /// Стратегия для генерации уникальных номенклатур
    /// </summary>
    public class NomenclatureStrategy : IAnonymizationStrategy
    {
        public AnonymizationType Type => AnonymizationType.Nomenclature;

        public string Anonymize(string originalValue)
        {
            var seed = (int)(DateTime.UtcNow.Ticks / TimeSpan.TicksPerMillisecond) + originalValue.GetHashCode();
            var faker = new Faker("ru") { Random = new Randomizer(seed) };
            var random = new Random(seed);

            string nomen = faker.Commerce.ProductName();
            int randomNum = random.Next(100, 999);

            return $"{nomen} ({randomNum})";
        }
    }
}

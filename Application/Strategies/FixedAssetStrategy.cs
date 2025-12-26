using Bogus;
using DataAnonymization.Application.Interfaces;
using DataAnonymization.Domain.Enums;

namespace DataAnonymization.Application.Strategies
{
    /// <summary>
    /// Стратегия для генерации уникальных основных средств
    /// </summary>
    public class FixedAssetStrategy : IAnonymizationStrategy
    {
        public AnonymizationType Type => AnonymizationType.FixedAsset;

        public string Anonymize(string originalValue)
        {
            var seed = (int)(DateTime.UtcNow.Ticks / TimeSpan.TicksPerMillisecond) + originalValue.GetHashCode();
            var faker = new Faker("ru") { Random = new Randomizer(seed) };
            var random = new Random(seed);

            string productName = faker.Commerce.ProductName();
            int inventoryNumber = random.Next(10000, 99999);

            return $"{productName} с ИН {inventoryNumber}";
        }
    }
}

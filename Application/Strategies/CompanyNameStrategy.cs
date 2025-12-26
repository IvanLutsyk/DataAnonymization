using DataAnonymization.Application.Interfaces;
using DataAnonymization.Domain.Enums;
using Bogus;
namespace DataAnonymization.Application.Strategies
{
    /// <summary>
    /// Стратегия для генерации уникальных названий компаний
    /// </summary>
    public class CompanyNameStrategy : IAnonymizationStrategy
    {
        public AnonymizationType Type => AnonymizationType.CompanyName;

        public string Anonymize(string originalValue)
        {
            // Создаем новый Faker с уникальным seed
            var seed = (int)(DateTime.UtcNow.Ticks / TimeSpan.TicksPerMillisecond) + originalValue.GetHashCode();
            var faker = new Faker("ru") { Random = new Randomizer(seed) };

            return faker.Company.CompanyName();
        }
    }
}

using Bogus;
using Bogus.DataSets;
using DataAnonymization.Application.Interfaces;
using DataAnonymization.Domain.Enums;

namespace DataAnonymization.Application.Strategies
{
    /// <summary>
    /// Стратегия для генерации уникальных ФИО
    /// </summary>
    public class FullNameStrategy : IAnonymizationStrategy
    {
        public AnonymizationType Type => AnonymizationType.FullName;

        public string Anonymize(string originalValue)
        {
            var seed = (int)(DateTime.UtcNow.Ticks / TimeSpan.TicksPerMillisecond) + originalValue.GetHashCode();
            var faker = new Faker("ru") { Random = new Randomizer(seed) };

            return faker.Name.FullName(Name.Gender.Male);
        }
    }
}

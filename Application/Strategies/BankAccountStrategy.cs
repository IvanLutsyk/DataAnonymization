using DataAnonymization.Application.Interfaces;
using DataAnonymization.Domain.Enums;
using System.Text;

namespace DataAnonymization.Application.Strategies
{
    /// <summary>
    /// Стратегия для генерации уникальных IBAN
    /// </summary>
    public class BankAccountStrategy : IAnonymizationStrategy
    {
        public AnonymizationType Type => AnonymizationType.BankAccount;

        public string Anonymize(string originalValue)
        {
            // Создаем новый Random с seed на основе текущего времени + хеш исходного значения
            var seed = (int)(DateTime.UtcNow.Ticks / TimeSpan.TicksPerMillisecond) + originalValue.GetHashCode();
            var random = new Random(seed);

            StringBuilder sb = new StringBuilder("KZ");
            for (int i = 0; i < 18; i++)
            {
                sb.Append(random.Next(0, 10));
            }

            return sb.ToString();
        }
    }
}

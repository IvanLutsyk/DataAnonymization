using DataAnonymization.Domain.Enums;

namespace DataAnonymization.Application.Interfaces
{
    /// <summary>
    /// Интерфейс стратегии обезличивания данных.
    /// Каждая стратегия реализует свой способ генерации случайных данных.
    /// Используется паттерн Strategy для возможности добавления новых типов обезличивания.
    /// </summary>
    public interface IAnonymizationStrategy
    {
        /// <summary>
        /// Тип стратегии обезличивания
        /// </summary>
        AnonymizationType Type { get; }

        /// <summary>
        /// Метод для генерации обезличенного значения
        /// </summary>
        /// <param name="originalValue">Исходное значение (может не использоваться в некоторых стратегиях)</param>
        /// <returns>Новое обезличенное значение</returns>
        string Anonymize(string originalValue);
    }
}

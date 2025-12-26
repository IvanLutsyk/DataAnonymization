using DataAnonymization.Application.Interfaces;
using DataAnonymization.Domain.Enums;

namespace DataAnonymization.Application.Services
{
    /// <summary>
    /// Фабрика для получения нужной стратегии обезличивания по типу.
    /// Использует паттерн Factory для централизованного управления стратегиями.
    /// Автоматически регистрирует все доступные стратегии через Dependency Injection.
    /// </summary>
    public class AnonymizationStrategyFactory
    {
        // Словарь для быстрого доступа к стратегиям по типу
        private readonly Dictionary<AnonymizationType, IAnonymizationStrategy> strategies;

        /// <summary>
        /// Конструктор фабрики. Получает все зарегистрированные стратегии через DI
        /// и создает словарь для быстрого поиска по типу.
        /// </summary>
        /// <param name="strategiesList">Список всех зарегистрированных стратегий</param>
        public AnonymizationStrategyFactory(IEnumerable<IAnonymizationStrategy> strategiesList)
        {
            // Создаем словарь: ключ - тип стратегии, значение - экземпляр стратегии
            strategies = strategiesList.ToDictionary(s => s.Type);
        }

        /// <summary>
        /// Получает стратегию обезличивания по указанному типу
        /// </summary>
        /// <param name="type">Тип стратегии</param>
        /// <returns>Экземпляр стратегии</returns>
        /// <exception cref="InvalidOperationException">Если стратегия не найдена</exception>
        public IAnonymizationStrategy GetStrategy(AnonymizationType type)
        {
            if (strategies.TryGetValue(type, out var strategy))
            {
                return strategy;
            }
            throw new InvalidOperationException($"Стратегия для типа {type} не найдена");
        }
    }
}

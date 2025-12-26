namespace DataAnonymization.Application.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса обезличивания данных.
    /// Определяет контракт для работы с базой данных PostgreSQL.
    /// </summary>
    public interface IAnonymizationService
    {
        /// <summary>
        /// Выполняет обезличивание всех полей для указанного клиента во всех таблицах
        /// в рамках одной транзакции. При ошибке откатывает все изменения.
        /// </summary>
        /// <param name="customerId">Идентификатор клиента (Guid)</param>
        /// <returns>Словарь с количеством обработанных записей по каждой таблице</returns>
        Task<Dictionary<string, int>> AnonymizeByCustomerIdAsync(Guid customerId);
    }
}

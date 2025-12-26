namespace DataAnonymization.Domain.Entities
{
    /// <summary>
    /// Сущность для логирования операций обезличивания.
    /// Хранит информацию о том, когда и для какого клиента было выполнено обезличивание,
    /// сколько записей было обработано и был ли процесс успешным.
    /// </summary>
    public class AnonymizationLog
    {
        /// <summary>
        /// Уникальный идентификатор записи лога
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Идентификатор клиента, для которого выполнялось обезличивание
        /// </summary>
        public Guid CustomerId { get; private set; }

        /// <summary>
        /// Общее количество обработанных записей во всех таблицах
        /// </summary>
        public int TotalRecordsProcessed { get; private set; }

        /// <summary>
        /// Дата и время выполнения операции обезличивания
        /// </summary>
        public DateTime ProcessedAt { get; private set; }

        /// <summary>
        /// Флаг успешности операции (true - успешно, false - произошла ошибка)
        /// </summary>
        public bool IsSuccessful { get; private set; }

        /// <summary>
        /// Сообщение об ошибке (если операция завершилась неудачно)
        /// </summary>
        public string? ErrorMessage { get; private set; }

        /// <summary>
        /// JSON с детальной информацией о количестве обработанных записей по каждой таблице
        /// </summary>
        public string ProcessedTablesJson { get; private set; } = string.Empty;

        /// <summary>
        /// Конструктор для создания новой записи лога
        /// </summary>
        /// <param name="customerId">ID клиента</param>
        /// <param name="totalRecords">Общее количество обработанных записей</param>
        /// <param name="isSuccessful">Флаг успешности операции</param>
        /// <param name="processedTablesJson">JSON с детальной статистикой по таблицам</param>
        /// <param name="errorMessage">Сообщение об ошибке (опционально)</param>
        public AnonymizationLog(Guid customerId, int totalRecords, bool isSuccessful,
            string processedTablesJson, string? errorMessage = null)
        {
            Id = Guid.NewGuid();
            CustomerId = customerId;
            TotalRecordsProcessed = totalRecords;
            IsSuccessful = isSuccessful;
            ProcessedTablesJson = processedTablesJson;
            ErrorMessage = errorMessage;
            ProcessedAt = DateTime.UtcNow;
        }
    }
}

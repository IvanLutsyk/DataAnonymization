namespace DataAnonymization.Application.DTOs
{
    /// <summary>
    /// DTO для ответа на запрос обезличивания данных.
    /// Содержит информацию о результате операции, статистику обработки
    /// и возможные ошибки.
    /// </summary>
    public class AnonymizeResponse
    {
        /// <summary>
        /// Флаг успешности операции
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Идентификатор клиента, для которого выполнялось обезличивание
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// Словарь с количеством обработанных записей по каждой таблице.
        /// Ключ - название таблицы, значение - количество обработанных записей.
        /// </summary>
        public Dictionary<string, int> ProcessedByTable { get; set; } = new();

        /// <summary>
        /// Общее количество обработанных записей во всех таблицах
        /// </summary>
        public int TotalRecordsProcessed { get; set; }

        /// <summary>
        /// Сообщение о результате операции
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Список ошибок, если они возникли в процессе обезличивания
        /// </summary>
        public List<string> Errors { get; set; } = new();

        /// <summary>
        /// Дата и время выполнения операции
        /// </summary>
        public DateTime ProcessedAt { get; set; }
    }
}

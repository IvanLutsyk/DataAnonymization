using DataAnonymization.Application.DTOs;
using DataAnonymization.Application.Interfaces;

namespace DataAnonymization.Application.UseCases
{
    /// <summary>
    /// Use Case для обезличивания всех данных, связанных с клиентом, по его ID.
    /// Этот класс координирует процесс обезличивания, обрабатывает ошибки и формирует ответ.
    /// Он следует принципам Clean Architecture, инкапсулируя бизнес-логику приложения.
    /// 
    /// Ключевые обязанности:
    /// - Инициирует процесс обезличивания через внедренный сервис.
    /// - Фиксирует и регистрирует результаты или ошибки.
    /// - Строит объект ответа с деталями о успехе, обработанных записях и любых ошибках.
    /// 
    /// Зависимости:
    /// - IAnonymizationService: Сервис, выполняющий фактическое обезличивание в базе данных.
    /// - ILogger: Для регистрации выполнения use case.
    /// </summary>
    public class AnonymizeByCustomerIdUseCase : IAnonymizeByCustomerIdUseCase
    {
        /// <summary>
        /// Сервис для выполнения обезличивания в базе данных.
        /// </summary>
        private readonly IAnonymizationService service;

        /// <summary>
        /// Логгер для записи событий и ошибок в этом use case.
        /// </summary>
        private readonly ILogger<AnonymizeByCustomerIdUseCase> logger;

        /// <summary>
        /// Инициализирует новый экземпляр AnonymizeByCustomerIdUseCase.
        /// </summary>
        /// <param name="anonymizationService">Сервис обезличивания.</param>
        /// <param name="useLogger">Экземпляр логгера для этого use case.</param>
        public AnonymizeByCustomerIdUseCase(
            IAnonymizationService anonymizationService,
            ILogger<AnonymizeByCustomerIdUseCase> useLogger)
        {
            service = anonymizationService;
            logger = useLogger;
        }

        /// <summary>
        /// Выполняет обезличивание для указанного клиента.
        /// Координирует вызов сервиса, обрабатывает результаты и исключения.
        /// </summary>
        /// <param name="customerId">Уникальный идентификатор клиента (Guid).</param>
        /// <returns>Объект AnonymizeResponse, содержащий исход операции, включая статистику.</returns>
        public async Task<AnonymizeResponse> ExecuteAsync(Guid customerId)
        {
            // Инициализируем объект ответа
            var response = new AnonymizeResponse
            {
                CustomerId = customerId,
                ProcessedAt = DateTime.UtcNow
            };

            try
            {
                // Регистрируем начало операции
                logger.LogInformation(
                    "Начало обезличивания всех данных для Customer_ID: {CustomerId}",
                    customerId);

                // Вызываем сервис для выполнения обезличивания (в рамках транзакции)
                response.ProcessedByTable = await service.AnonymizeByCustomerIdAsync(customerId);

                // Вычисляем общее количество обработанных записей
                response.TotalRecordsProcessed = response.ProcessedByTable.Values.Sum();
                response.Success = true;

                // Устанавливаем сообщение об успехе
                response.Message = $"Успешно обезличено {response.TotalRecordsProcessed} записей " +
                                   $"для Customer_ID {customerId} в {response.ProcessedByTable.Count} таблицах";

                // Регистрируем успешное завершение
                logger.LogInformation(
                    "Обезличивание завершено. Customer_ID: {CustomerId}, обработано записей: {Total}",
                    customerId, response.TotalRecordsProcessed);
            }
            catch (Exception ex)
            {
                // Устанавливаем флаги неудачи и добавляем сообщение об ошибке
                response.Success = false;
                response.Errors.Add(ex.Message);

                // Регистрируем ошибку
                logger.LogError(ex,
                    "Ошибка при обезличивании для Customer_ID: {CustomerId}",
                    customerId);
            }

            return response;
        }
    }
}
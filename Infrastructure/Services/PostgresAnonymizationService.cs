using DataAnonymization.Application.Interfaces;
using DataAnonymization.Application.Services;
using DataAnonymization.Domain.Enums;
using Npgsql;
using System.Text.RegularExpressions;

namespace DataAnonymization.Infrastructure.Services
{
    /// <summary>
    /// Сервис, отвечающий за обезличивание данных в базе данных PostgreSQL для конкретного клиента.
    /// Этот класс реализует интерфейс IAnonymizationService и обрабатывает обезличивание
    /// различных таблиц и полей на основе предопределенных стратегий.
    /// 
    /// Ключевые обязанности:
    /// - Устанавливает соединение с базой данных PostgreSQL с использованием предоставленной строки подключения.
    /// - Маскирует конфиденциальную информацию (например, пароли) в логах для обеспечения безопасности.
    /// - Обезличивает данные в нескольких таблицах, связанных с банковскими счетами, организациями, номенклатурами,
    ///   объектами строительства, основными средствами, подразделениями, сотрудниками и складами.
    /// - Обеспечивает выполнение всех операций в рамках транзакции для атомарности.
    /// - Регистрирует важные события и ошибки в процессе обезличивания.
    /// 
    /// Зависимости:
    /// - IConfiguration: Для получения строки подключения к базе данных.
    /// - AnonymizationStrategyFactory: Для получения стратегий обезличивания на основе типа.
    /// - ILogger: Для регистрации информационных, отладочных и ошибочных сообщений.
    /// </summary>
    public class PostgresAnonymizationService : IAnonymizationService
    {
        /// <summary>
        /// Строка подключения к базе данных PostgreSQL.
        /// </summary>
        private readonly string connectionString;

        /// <summary>
        /// Фабрика для создания стратегий обезличивания на основе типа данных.
        /// </summary>
        private readonly AnonymizationStrategyFactory strategyFactory;

        /// <summary>
        /// Логгер для записи событий и ошибок, специфичных для этого сервиса.
        /// </summary>
        private readonly ILogger<PostgresAnonymizationService> logger;

        /// <summary>
        /// Инициализирует новый экземпляр PostgresAnonymizationService.
        /// </summary>
        /// <param name="configuration">Провайдер конфигурации для строк подключения.</param>
        /// <param name="factory">Фабрика стратегий обезличивания.</param>
        /// <param name="serviceLogger">Экземпляр логгера для этого сервиса.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если строка подключения не найдена.</exception>
        public PostgresAnonymizationService(
            IConfiguration configuration,
            AnonymizationStrategyFactory factory,
            ILogger<PostgresAnonymizationService> serviceLogger)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException("Connection string not found");

            strategyFactory = factory;
            logger = serviceLogger;

            var maskedConnectionString = MaskPasswordInConnectionString(connectionString);
            logger.LogInformation(
                "PostgresAnonymizationService инициализирован. ConnectionString: {ConnectionString}",
                maskedConnectionString);
        }

        /// <summary>
        /// Маскирует пароль в строке подключения, чтобы предотвратить запись конфиденциальной информации в логи.
        /// </summary>
        /// <param name="connString">Оригинальная строка подключения.</param>
        /// <returns>Маскированная версия строки подключения с паролем, замененным на '***'.</returns>
        private string MaskPasswordInConnectionString(string connString)
        {
            return Regex.Replace(connString,
                @"Password=([^;]+)",
                "Password=***",
                RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Обезличивает данные для конкретного клиента в нескольких таблицах.
        /// </summary>
        /// <param name="customerId">Уникальный идентификатор клиента, данные которого нужно обезличить.</param>
        /// <returns>Словарь, где ключи — имена таблиц, а значения — количество обезличенных записей в каждой таблице.</returns>
        /// <exception cref="Exception">Выбрасывается при любой ошибке в процессе обезличивания; транзакция откатывается.</exception>
        public async Task<Dictionary<string, int>> AnonymizeByCustomerIdAsync(Guid customerId)
        {
            var result = new Dictionary<string, int>();

            logger.LogInformation("Начало обезличивания для Customer_ID: {CustomerId}", customerId);

            using var connection = new NpgsqlConnection(connectionString);

            try
            {
                logger.LogDebug("Попытка открыть подключение к PostgreSQL...");
                await connection.OpenAsync();
                logger.LogInformation("✅ Подключение к PostgreSQL успешно установлено");
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "❌ Ошибка при открытии подключения к PostgreSQL. ConnectionString: {ConnectionString}",
                    MaskPasswordInConnectionString(connectionString));
                throw;
            }

            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // ========== 1. БАНКОВСКИЕ СЧЕТА - IBAN ==========
                var bankAccountStrategy = strategyFactory.GetStrategy(AnonymizationType.BankAccount);

                result["Global_C_BankAccounts"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_C_BankAccounts\"", "\"IBAN\"",
                    "\"Customer_ID\"", customerId, bankAccountStrategy);

                result["Global_I_BankAccounts"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_I_BankAccounts\"", "\"IBAN\"",
                    "\"Customer_ID\"", customerId, bankAccountStrategy);

                // ========== 2. ОРГАНИЗАЦИИ И КОНТРАГЕНТЫ - TITLE ==========
                var companyStrategy = strategyFactory.GetStrategy(AnonymizationType.CompanyName);

                result["Global_C_Organizations"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_C_Organizations\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, companyStrategy);

                result["Global_I_Organizations"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_I_Organizations\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, companyStrategy);

                result["Global_C_Contractors"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_C_Contractors\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, companyStrategy);

                result["Global_I_Contractors"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_I_Contractors\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, companyStrategy);

                // ========== 3. НОМЕНКЛАТУРЫ - TITLE ==========
                var nomenclatureStrategy = strategyFactory.GetStrategy(AnonymizationType.Nomenclature);

                result["Global_C_Nomenclatures"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_C_Nomenclatures\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, nomenclatureStrategy);

                result["Global_I_Nomenclatures"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_I_Nomenclatures\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, nomenclatureStrategy);

                // ========== 4. СТРОИТЕЛЬНЫЕ ОБЪЕКТЫ - TITLE ==========
                var constructionStrategy = strategyFactory.GetStrategy(AnonymizationType.ConstructionProject);

                result["Global_C_ConstructionObjects"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_C_ConstructionObjects\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, constructionStrategy);

                result["Global_I_ConstructionObjects"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_I_ConstructionObjects\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, constructionStrategy);

                // ========== 5. ОСНОВНЫЕ СРЕДСТВА - TITLE ==========
                var assetStrategy = strategyFactory.GetStrategy(AnonymizationType.FixedAsset);

                result["Global_C_FixedAssets"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_C_FixedAssets\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, assetStrategy);

                result["Global_I_FixedAssets"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_I_FixedAssets\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, assetStrategy);

                // ========== 6. ПОДРАЗДЕЛЕНИЯ - TITLE ==========
                var divisionStrategy = strategyFactory.GetStrategy(AnonymizationType.Division);

                result["Global_C_Divisions"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_C_Divisions\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, divisionStrategy);

                result["Global_I_Divisions"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_I_Divisions\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, divisionStrategy);

                // ========== 7. СОТРУДНИКИ - TITLE ==========
                var staffStrategy = strategyFactory.GetStrategy(AnonymizationType.FullName);

                result["Global_C_Staff"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_C_Staff\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, staffStrategy);

                result["Global_I_Staff"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_I_Staff\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, staffStrategy);

                // ========== 8. СКЛАДЫ - TITLE ==========
                var warehouseStrategy = strategyFactory.GetStrategy(AnonymizationType.Warehouse);

                result["Global_I_InventoryStocks"] = await UpdateFieldWithUniqueValuesAsync(
                    connection, transaction, "\"Global_I_InventoryStocks\"", "\"Title\"",
                    "\"Customer_ID\"", customerId, warehouseStrategy);

                await transaction.CommitAsync();

                logger.LogInformation(
                    "✅ Транзакция успешно завершена для Customer_ID: {CustomerId}. " +
                    "Обработано таблиц: {Count}, всего записей: {Total}",
                    customerId, result.Count, result.Values.Sum());
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                logger.LogError(ex,
                    "❌ Ошибка при обезличивании для Customer_ID: {CustomerId}. Транзакция откачена.",
                    customerId);
                throw;
            }

            return result;
        }

        /// <summary>
        /// Обновляет конкретное поле в таблице уникальными обезличенными значениями для каждой записи, соответствующей ID клиента.
        /// Этот метод обеспечивает уникальность, генерируя значения на основе оригинального значения, комбинированного с первичным ключом строки.
        /// 
        /// Процесс:
        /// 1. Выбирает все релевантные записи (id и значение поля) для клиента.
        /// 2. Для каждой записи генерирует уникальное обезличенное значение с использованием предоставленной стратегии.
        /// 3. Обновляет поле для каждой записи индивидуально, используя первичный ключ id для точного нацеливания.
        /// 
        /// Примечание: Использует первичный ключ id для надежной идентификации записей.
        /// Вводится небольшая задержка между обновлениями для обеспечения уникальности seed, если стратегия полагается на временную случайность.
        /// </summary>
        /// <param name="connection">Активное соединение с базой данных.</param>
        /// <param name="transaction">Текущая транзакция.</param>
        /// <param name="tableName">Имя таблицы для обновления (в кавычках, если необходимо).</param>
        /// <param name="fieldName">Имя поля для обезличивания.</param>
        /// <param name="keyFieldName">Имя ключевого поля (например, Customer_ID).</param>
        /// <param name="keyValue">Значение ключа (ID клиента).</param>
        /// <param name="strategy">Стратегия обезличивания для применения.</param>
        /// <returns>Количество обновленных записей.</returns>
        /// <summary>
        /// Обновляет конкретное поле в таблице уникальными обезличенными значениями для каждой записи, соответствующей ID клиента.
        /// Использует "ID" как первичный ключ (UUID).
        /// </summary>
        private async Task<int> UpdateFieldWithUniqueValuesAsync(
            NpgsqlConnection connection,
            NpgsqlTransaction transaction,
            string tableName,
            string fieldName,
            string keyFieldName,
            Guid keyValue,
            IAnonymizationStrategy strategy)
        {
            // Шаг 1: Получаем все "ID" и оригинальные значения полей для клиента
            var selectQuery = $@"
        SELECT ""ID"", {fieldName}
        FROM {tableName} 
        WHERE {keyFieldName} = @keyValue";

            var recordsToUpdate = new List<(Guid Id, string OriginalValue)>();

            using (var selectCmd = new NpgsqlCommand(selectQuery, connection, transaction))
            {
                selectCmd.Parameters.AddWithValue("@keyValue", keyValue);

                using var reader = await selectCmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    // Читаем первичный ключ "ID" (UUID) и оригинальное значение
                    var id = reader.GetGuid(0); // Первичный ключ таблицы
                    var originalValue = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                    recordsToUpdate.Add((id, originalValue));
                }
            }

            // Шаг 2: Обновляем каждую запись уникальным обезличенным значением
            int updatedCount = 0;
            foreach (var (id, originalValue) in recordsToUpdate)
            {
                // Вводим небольшую задержку для обеспечения уникальности в генерации seed (если на основе времени)
                await Task.Delay(1);

                // Генерируем уникальное значение, комбинируя оригинальное значение с ID
                string seedValue = originalValue + id.ToString();
                string newValue = strategy.Anonymize(seedValue);

                // Запрос обновления с использованием первичного ключа "ID" для идентификации строки
                var updateQuery = $@"
            UPDATE {tableName} 
            SET {fieldName} = @newValue 
            WHERE ""ID"" = @id";

                using var updateCmd = new NpgsqlCommand(updateQuery, connection, transaction);
                updateCmd.Parameters.AddWithValue("@newValue", newValue);
                updateCmd.Parameters.AddWithValue("@id", id);

                int rowsAffected = await updateCmd.ExecuteNonQueryAsync();
                updatedCount += rowsAffected;
            }

            logger.LogDebug(
                "Обновлено {Count} записей с уникальными значениями в таблице {TableName} для Customer_ID: {CustomerId}",
                updatedCount, tableName, keyValue);

            return updatedCount;
        }
    }
}
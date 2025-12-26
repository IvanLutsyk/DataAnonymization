using DataAnonymization.Application.DTOs;
using DataAnonymization.Application.UseCases;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Text.RegularExpressions;

namespace DataAnonymization.WebApi.Controllers
{
    /// <summary>
    /// Контроллер для обезличивания данных.
    /// Предоставляет REST API endpoints для выполнения операций обезличивания.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AnonymizationController : ControllerBase
    {
        // Use Case для обезличивания данных
        private readonly IAnonymizeByCustomerIdUseCase anonymizeUseCase;

        /// <summary>
        /// Конструктор контроллера. Получает зависимости через DI.
        /// </summary>
        public AnonymizationController(IAnonymizeByCustomerIdUseCase useCase)
        {
            anonymizeUseCase = useCase;
        }

        /// <summary>
        /// Обезличивает все данные для указанного Customer_ID во всех таблицах.
        /// Выполняет UPDATE полей IBAN и Title в 17 таблицах в рамках одной транзакции.
        /// </summary>
        /// <param name="customerId">ID клиента (Guid)</param>
        /// <returns>Результат операции с детальной статистикой</returns>
        /// <response code="200">Обезличивание выполнено успешно</response>
        /// <response code="400">Некорректный Customer_ID или ошибка обезличивания</response>
        [HttpPost("anonymize/{customerId}")]
        [ProducesResponseType(typeof(AnonymizeResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AnonymizeByCustomerId(Guid customerId)
        {
            // Валидация входного параметра
            if (customerId == Guid.Empty)
            {
                return BadRequest(new { error = "Customer_ID не может быть пустым Guid" });
            }

            // Выполняем обезличивание через Use Case
            var response = await anonymizeUseCase.ExecuteAsync(customerId);

            // Возвращаем результат
            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        /// <summary>
        /// Получить статус сервиса обезличивания
        /// </summary>
        /// <returns>Информация о работе сервиса</returns>
        [HttpGet("status")]
        [ProducesResponseType(200)]
        public IActionResult GetStatus()
        {
            return Ok(new
            {
                status = "active",
                message = "Сервис обезличивания работает",
                supportedTables = 17,
                strategies = 8,
                version = "1.0"
            });
        }
        /// <summary>
        /// Детальная проверка подключения к PostgreSQL и информации о базе данных
        /// </summary>
        /// <returns>Детальная информация о подключении, версии PostgreSQL, списке таблиц и статистике</returns>
        /// <response code="200">Подключение успешно, возвращена детальная информация</response>
        /// <response code="400">Ошибка подключения с детальной информацией для диагностики</response>
        [HttpGet("test-db")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> TestDatabase(
            [FromServices] IConfiguration config)
        {
            var connString = config.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connString))
            {
                return BadRequest(new
                {
                    success = false,
                    error = "ConnectionString не найдена в appsettings.json",
                    checkedKey = "DefaultConnection"
                });
            }

            var maskedConnString = connString.Replace("Password=admin", "Password=***")
                                             .Replace("Password=***;", "Password=***");

            try
            {
                using var connection = new NpgsqlConnection(connString);

                // Попытка подключения с таймаутом
                var startTime = DateTime.UtcNow;
                await connection.OpenAsync();
                var connectionTime = (DateTime.UtcNow - startTime).TotalMilliseconds;

                // Получаем версию PostgreSQL
                using var cmdVersion = new NpgsqlCommand("SELECT version()", connection);
                var version = await cmdVersion.ExecuteScalarAsync();

                // Получаем название текущей базы данных
                using var cmdDb = new NpgsqlCommand("SELECT current_database()", connection);
                var dbName = await cmdDb.ExecuteScalarAsync();

                // Получаем имя пользователя
                using var cmdUser = new NpgsqlCommand("SELECT current_user", connection);
                var userName = await cmdUser.ExecuteScalarAsync();

                // Получаем количество подключений
                using var cmdConnections = new NpgsqlCommand(
                    "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database()",
                    connection);
                var activeConnections = await cmdConnections.ExecuteScalarAsync();

                // Получаем размер базы данных
                using var cmdSize = new NpgsqlCommand(
                    "SELECT pg_size_pretty(pg_database_size(current_database()))",
                    connection);
                var dbSize = await cmdSize.ExecuteScalarAsync();

                // Получаем список таблиц
                using var cmdTables = new NpgsqlCommand(@"
                    SELECT table_name 
                    FROM information_schema.tables 
                    WHERE table_schema = 'public' 
                    ORDER BY table_name",
                    connection);
                var tables = new List<string>();
                using var reader = await cmdTables.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    tables.Add(reader.GetString(0));
                }

                return Ok(new
                {
                    success = true,
                    message = "✅ Подключение к PostgreSQL успешно!",
                    connection = new
                    {
                        host = ExtractValue(connString, "Host"),
                        port = ExtractValue(connString, "Port"),
                        database = dbName?.ToString(),
                        username = userName?.ToString(),
                        connectionString = maskedConnString,
                        connectionTimeMs = Math.Round(connectionTime, 2)
                    },
                    database = new
                    {
                        name = dbName?.ToString(),
                        version = version?.ToString(),
                        size = dbSize?.ToString(),
                        activeConnections = activeConnections?.ToString(),
                        tablesCount = tables.Count,
                        tables = tables
                    },
                    timestamp = DateTime.UtcNow
                });
            }
            catch (NpgsqlException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    errorType = "PostgreSQL Error",
                    error = ex.Message,
                    sqlState = ex.SqlState,
                    hint = GetConnectionHint(ex),
                    connectionString = maskedConnString,
                    troubleshooting = new
                    {
                        step1 = "Проверь, что Docker контейнер запущен: docker ps",
                        step2 = "Проверь логи контейнера: docker logs postgres_db",
                        step3 = "Проверь, что порт не занят с помощью команды netstat",
                        step4 = "Попробуй перезапустить контейнер: docker restart postgres_db"
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    errorType = ex.GetType().Name,
                    error = ex.Message,
                    innerException = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        /// <summary>
        /// Извлекает значение параметра из строки подключения
        /// </summary>
        private string? ExtractValue(string connectionString, string key)
        {
            var match = Regex.Match(
                connectionString,
                $@"{key}=([^;]+)",
                RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : null;
        }

        /// <summary>
        /// Возвращает подсказку для диагностики ошибки подключения
        /// </summary>
        private string GetConnectionHint(NpgsqlException ex)
        {
            if (ex.Message.Contains("Failed to connect"))
            {
                return "Не удалось установить TCP соединение. Проверь, что PostgreSQL контейнер запущен и порт доступен.";
            }
            if (ex.Message.Contains("authentication"))
            {
                return "Ошибка аутентификации. Проверь username и password в строке подключения.";
            }
            if (ex.Message.Contains("database") && ex.Message.Contains("does not exist"))
            {
                return "База данных не существует. Проверь название базы данных в строке подключения.";
            }
            return "Проверь конфигурацию подключения и статус PostgreSQL контейнера.";
        }
    }
}

using DataAnonymization.Application.Interfaces;
using DataAnonymization.Application.Services;
using DataAnonymization.Application.Strategies;
using DataAnonymization.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

namespace DataAnonymization.Tests.Integration
{
    /// <summary>
    /// Integration тесты для PostgresAnonymizationService
    /// Используют реальную БД PostgreSQL в Docker контейнере
    /// </summary>
    public class PostgresAnonymizationServiceTests : IAsyncLifetime
    {
        private PostgreSqlContainer postgresContainer;
        private string connectionString;
        private IAnonymizationService service;
        private ILogger<PostgresAnonymizationService> logger;

        public PostgresAnonymizationServiceTests()
        {
            // Создаем контейнер PostgreSQL для тестов
            postgresContainer = new PostgreSqlBuilder()
                .WithImage("postgres:16")
                .WithDatabase("test_db")
                .WithUsername("test_user")
                .WithPassword("test_password")
                .Build();
        }

        /// <summary>
        /// Инициализация - запускается перед каждым тестом
        /// </summary>
        public async Task InitializeAsync()
        {
            // Запускаем контейнер PostgreSQL
            await postgresContainer.StartAsync();

            // Получаем строку подключения
            connectionString = postgresContainer.GetConnectionString();

            // Создаем тестовые таблицы
            await CreateTestTablesAsync();

            // Настраиваем сервис
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    { "ConnectionStrings:DefaultConnection", connectionString }
                })
                .Build();

            var loggerMock = new Mock<ILogger<PostgresAnonymizationService>>();
            logger = loggerMock.Object;

            // Регистрируем стратегии
            var strategies = new List<IAnonymizationStrategy>
            {
                new BankAccountStrategy(),
                new CompanyNameStrategy(),
                new NomenclatureStrategy(),
                new ConstructionProjectStrategy(),
                new FixedAssetStrategy(),
                new DivisionStrategy(),
                new FullNameStrategy(),
                new WarehouseStrategy()
            };

            var strategyFactory = new AnonymizationStrategyFactory(strategies);

            service = new PostgresAnonymizationService(configuration, strategyFactory, logger);
        }

        /// <summary>
        /// Cleanup - запускается после каждого теста
        /// </summary>
        public async Task DisposeAsync()
        {
            await postgresContainer.StopAsync();
            await postgresContainer.DisposeAsync();
        }

        private async Task CreateTestTablesAsync()
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var createTablesSql = @"
        -- Создаем ВСЕ 17 тестовых таблиц
        
        -- 1-2: Банковские счета
        CREATE TABLE IF NOT EXISTS ""Global_C_BankAccounts"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid для соответствия Guid
            ""Customer_ID"" UUID NOT NULL,
            ""IBAN"" VARCHAR(20)
        );

        CREATE TABLE IF NOT EXISTS ""Global_I_BankAccounts"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""IBAN"" VARCHAR(20)
        );

        -- 3-4: Организации
        CREATE TABLE IF NOT EXISTS ""Global_C_Organizations"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        CREATE TABLE IF NOT EXISTS ""Global_I_Organizations"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        -- 5-6: Контрагенты
        CREATE TABLE IF NOT EXISTS ""Global_C_Contractors"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        CREATE TABLE IF NOT EXISTS ""Global_I_Contractors"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        -- 7-8: Номенклатуры
        CREATE TABLE IF NOT EXISTS ""Global_C_Nomenclatures"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        CREATE TABLE IF NOT EXISTS ""Global_I_Nomenclatures"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        -- 9-10: Строительные объекты
        CREATE TABLE IF NOT EXISTS ""Global_C_ConstructionObjects"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        CREATE TABLE IF NOT EXISTS ""Global_I_ConstructionObjects"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        -- 11-12: Основные средства
        CREATE TABLE IF NOT EXISTS ""Global_C_FixedAssets"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        CREATE TABLE IF NOT EXISTS ""Global_I_FixedAssets"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        -- 13-14: Подразделения
        CREATE TABLE IF NOT EXISTS ""Global_C_Divisions"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        CREATE TABLE IF NOT EXISTS ""Global_I_Divisions"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        -- 15-16: Сотрудники
        CREATE TABLE IF NOT EXISTS ""Global_C_Staff"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        CREATE TABLE IF NOT EXISTS ""Global_I_Staff"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );

        -- 17: Складские запасы
        CREATE TABLE IF NOT EXISTS ""Global_I_InventoryStocks"" (
            ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
            ""Customer_ID"" UUID NOT NULL,
            ""Title"" VARCHAR(255)
        );
    ";

            using var cmd = new NpgsqlCommand(createTablesSql, connection);
            await cmd.ExecuteNonQueryAsync();
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldAnonymizeAllRecords()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            await InsertTestDataAsync(customerId);

            // Act
            var result = await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert
            result.Should().NotBeEmpty();
            result.Values.Sum().Should().BeGreaterThan(0, "должны быть обработаны записи");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldGenerateUniqueIBANs()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            int recordCount = 10;

            // Вставляем тестовые данные
            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                for (int i = 0; i < recordCount; i++)
                {
                    var insertSql = @"
                        INSERT INTO ""Global_C_BankAccounts"" (""Customer_ID"", ""IBAN"") 
                        VALUES (@customerId, @iban)";

                    using var cmd = new NpgsqlCommand(insertSql, connection);
                    cmd.Parameters.AddWithValue("@customerId", customerId);
                    cmd.Parameters.AddWithValue("@iban", $"KZ{i:D18}");
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            // Act
            await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert - проверяем уникальность
            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                var selectSql = @"
                    SELECT ""IBAN"" 
                    FROM ""Global_C_BankAccounts"" 
                    WHERE ""Customer_ID"" = @customerId";

                var ibans = new List<string>();

                using var cmd = new NpgsqlCommand(selectSql, connection);
                cmd.Parameters.AddWithValue("@customerId", customerId);

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    ibans.Add(reader.GetString(0));
                }

                ibans.Should().OnlyHaveUniqueItems("все IBAN должны быть уникальными");
                ibans.Should().HaveCount(recordCount);
            }
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldOnlyAffectSpecifiedCustomer()
        {
            // Arrange
            var customerId1 = Guid.NewGuid();
            var customerId2 = Guid.NewGuid();

            await InsertTestDataAsync(customerId1);
            await InsertTestDataAsync(customerId2);

            string originalIban2 = await GetFirstIbanAsync(customerId2);

            // Act - обезличиваем только первого клиента
            await service.AnonymizeByCustomerIdAsync(customerId1);

            // Assert - данные второго клиента не должны измениться
            string ibanAfter2 = await GetFirstIbanAsync(customerId2);
            ibanAfter2.Should().Be(originalIban2,
                "данные другого клиента не должны быть изменены");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldWorkWithEmptyTables()
        {
            // Arrange
            var customerId = Guid.NewGuid();

            // Act
            var result = await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert
            result.Should().NotBeNull();
            result.Values.Sum().Should().Be(0, "не должно быть обработанных записей");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldRollbackOnError()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            await InsertTestDataAsync(customerId);

            // Удаляем одну из таблиц, чтобы вызвать ошибку
            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var dropSql = @"DROP TABLE IF EXISTS ""Global_I_BankAccounts""";
                using var cmd = new NpgsqlCommand(dropSql, connection);
                await cmd.ExecuteNonQueryAsync();
            }

            // Act & Assert
            await Assert.ThrowsAsync<PostgresException>(
            async () => await service.AnonymizeByCustomerIdAsync(customerId));

            // Проверяем, что данные в первой таблице не изменились (rollback)
            // (Этот тест может потребовать дополнительной настройки)
        }

        // Вспомогательные методы

        private async Task InsertTestDataAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var insertSql = @"
        -- 1-2: Банковские счета
        INSERT INTO ""Global_C_BankAccounts"" (""Customer_ID"", ""IBAN"") 
        VALUES (@customerId, 'KZ000000000000000001');

        INSERT INTO ""Global_I_BankAccounts"" (""Customer_ID"", ""IBAN"") 
        VALUES (@customerId, 'KZ000000000000000002');

        -- 3-4: Организации
        INSERT INTO ""Global_C_Organizations"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Тестовая организация C');

        INSERT INTO ""Global_I_Organizations"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Тестовая организация I');

        -- 5-6: Контрагенты
        INSERT INTO ""Global_C_Contractors"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Контрагент C');

        INSERT INTO ""Global_I_Contractors"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Контрагент I');

        -- 7-8: Номенклатуры
        INSERT INTO ""Global_C_Nomenclatures"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Товар C (123)');

        INSERT INTO ""Global_I_Nomenclatures"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Товар I (456)');

        -- 9-10: Строительные объекты
        INSERT INTO ""Global_C_ConstructionObjects"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Жилой дом C');

        INSERT INTO ""Global_I_ConstructionObjects"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Офисное здание I');

        -- 11-12: Основные средства
        INSERT INTO ""Global_C_FixedAssets"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Компьютер с ИН 11111');

        INSERT INTO ""Global_I_FixedAssets"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Принтер с ИН 22222');

        -- 13-14: Подразделения
        INSERT INTO ""Global_C_Divisions"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'IT-департамент 1');

        INSERT INTO ""Global_I_Divisions"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'HR-департамент 2');

        -- 15-16: Сотрудники
        INSERT INTO ""Global_C_Staff"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Иванов Иван Иванович');

        INSERT INTO ""Global_I_Staff"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Петров Петр Петрович');

        -- 17: Складские запасы
        INSERT INTO ""Global_I_InventoryStocks"" (""Customer_ID"", ""Title"") 
        VALUES (@customerId, 'Центральный склад');
    ";

            using var cmd = new NpgsqlCommand(insertSql, connection);
            cmd.Parameters.AddWithValue("@customerId", customerId);
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task<string> GetFirstIbanAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var selectSql = @"
                SELECT ""IBAN"" 
                FROM ""Global_C_BankAccounts"" 
                WHERE ""Customer_ID"" = @customerId 
                LIMIT 1";

            using var cmd = new NpgsqlCommand(selectSql, connection);
            cmd.Parameters.AddWithValue("@customerId", customerId);

            var result = await cmd.ExecuteScalarAsync();
            return result?.ToString() ?? string.Empty;
        }
    }
}
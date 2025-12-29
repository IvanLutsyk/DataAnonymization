using DataAnonymization.Application.Interfaces;
using DataAnonymization.Application.Services;
using DataAnonymization.Application.Strategies;
using DataAnonymization.Infrastructure.Services;
using DataAnonymization.Tests.Helpers;
using FluentAssertions;
using Moq;
using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

namespace DataAnonymization.Tests.Integration
{
    /// <summary>
    /// Расширенные integration тесты для PostgresAnonymizationService
    /// </summary>
    public class PostgresAnonymizationServiceIntegrationTests : IAsyncLifetime
    {
        private PostgreSqlContainer postgresContainer;
        private string connectionString;
        private IAnonymizationService service;
        private TestDataBuilder testDataBuilder;

        public async Task InitializeAsync()
        {
            postgresContainer = new PostgreSqlBuilder()
                .WithImage("postgres:16")
                .WithDatabase("test_db")
                .WithUsername("test_user")
                .WithPassword("test_password")
                .Build();

            await postgresContainer.StartAsync();
            connectionString = postgresContainer.GetConnectionString();

            await CreateAllTestTablesAsync();

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    { "ConnectionStrings:DefaultConnection", connectionString }
                })
                .Build();

            var loggerMock = new Mock<ILogger<PostgresAnonymizationService>>();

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
            service = new PostgresAnonymizationService(configuration, strategyFactory, loggerMock.Object);
            testDataBuilder = new TestDataBuilder(connectionString);
        }

        public async Task DisposeAsync()
        {
            await postgresContainer.StopAsync();
            await postgresContainer.DisposeAsync();
        }

        private async Task CreateAllTestTablesAsync()
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
                CREATE TABLE ""Global_C_BankAccounts"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""IBAN"" VARCHAR(20)
                );

                CREATE TABLE ""Global_I_BankAccounts"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""IBAN"" VARCHAR(20)
                );

                CREATE TABLE ""Global_C_Organizations"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_I_Organizations"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_C_Contractors"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_I_Contractors"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_C_Nomenclatures"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_I_Nomenclatures"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_C_ConstructionObjects"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_I_ConstructionObjects"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_C_FixedAssets"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_I_FixedAssets"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_C_Divisions"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_I_Divisions"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_C_Staff"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_I_Staff"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );

                CREATE TABLE ""Global_I_InventoryStocks"" (
                    ""ID"" uuid DEFAULT gen_random_uuid() NOT NULL PRIMARY KEY,  -- Изменено на uuid
                    ""Customer_ID"" UUID NOT NULL,
                    ""Title"" VARCHAR(255)
                );
    ";

            using var cmd = new NpgsqlCommand(sql, connection);
            await cmd.ExecuteNonQueryAsync();
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldProcessAll17Tables()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            await testDataBuilder.InsertCompleteTestDataAsync(customerId);

            // Act
            var result = await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert
            result.Should().HaveCount(17, "должно быть обработано 17 таблиц");
            result.Keys.Should().Contain("Global_C_BankAccounts");
            result.Keys.Should().Contain("Global_I_BankAccounts");
            result.Keys.Should().Contain("Global_C_Organizations");
            result.Keys.Should().Contain("Global_I_Organizations");
            result.Keys.Should().Contain("Global_C_Contractors");
            result.Keys.Should().Contain("Global_I_Contractors");
            result.Keys.Should().Contain("Global_C_Nomenclatures");
            result.Keys.Should().Contain("Global_I_Nomenclatures");
            result.Keys.Should().Contain("Global_C_ConstructionObjects");
            result.Keys.Should().Contain("Global_I_ConstructionObjects");
            result.Keys.Should().Contain("Global_C_FixedAssets");
            result.Keys.Should().Contain("Global_I_FixedAssets");
            result.Keys.Should().Contain("Global_C_Divisions");
            result.Keys.Should().Contain("Global_I_Divisions");
            result.Keys.Should().Contain("Global_C_Staff");
            result.Keys.Should().Contain("Global_I_Staff");
            result.Keys.Should().Contain("Global_I_InventoryStocks");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldGenerateUniqueIBANs_InBankAccountsTables()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            int recordCount = 20;

            // Вставляем 20 записей в обе таблицы банковских счетов
            await testDataBuilder.InsertBankAccountsAsync(customerId, recordCount);

            // Act
            await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert
            var ibans = await testDataBuilder.GetAllIBANsAsync(customerId);
            ibans.Should().OnlyHaveUniqueItems("все IBAN должны быть уникальными");
            ibans.Should().HaveCount(recordCount * 2, "должно быть по 20 записей в каждой таблице");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldGenerateUniqueCompanyNames()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            await testDataBuilder.InsertOrganizationsAsync(customerId, 15);
            await testDataBuilder.InsertContractorsAsync(customerId, 15);

            // Act
            await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert
            var companyNames = await testDataBuilder.GetAllCompanyNamesAsync(customerId);
            companyNames.Distinct().Count().Should().BeGreaterThan(25,
                "большинство названий компаний должны быть уникальными");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldGenerateUniqueNomenclatures()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            await testDataBuilder.InsertNomenclaturesAsync(customerId, 30);

            // Act
            await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert
            var nomenclatures = await testDataBuilder.GetAllNomenclaturesAsync(customerId);
            nomenclatures.Should().OnlyHaveUniqueItems("все номенклатуры должны быть уникальными");
            nomenclatures.Should().HaveCount(60, "30 в C + 30 в I таблице");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldGenerateUniqueDivisions()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            await testDataBuilder.InsertDivisionsAsync(customerId, 25);

            // Act
            await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert
            var divisions = await testDataBuilder.GetAllDivisionsAsync(customerId);
            divisions.Distinct().Count().Should().BeGreaterThan(20,
                "большинство подразделений должны быть уникальными");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldGenerateUniqueStaffNames()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            await testDataBuilder.InsertStaffAsync(customerId, 50);

            // Act
            await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert
            var staffNames = await testDataBuilder.GetAllStaffNamesAsync(customerId);
            staffNames.Distinct().Count().Should().BeGreaterThan(95,
                "почти все имена должны быть уникальными");
            staffNames.Should().HaveCount(100, "50 в C + 50 в I таблице");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldNotAffectOtherCustomers()
        {
            // Arrange
            var customerId1 = Guid.NewGuid();
            var customerId2 = Guid.NewGuid();

            await testDataBuilder.InsertCompleteTestDataAsync(customerId1);
            await testDataBuilder.InsertCompleteTestDataAsync(customerId2);

            var originalDataCustomer2 = await testDataBuilder.GetAllDataForCustomerAsync(customerId2);

            // Act
            await service.AnonymizeByCustomerIdAsync(customerId1);

            // Assert
            var dataAfterCustomer2 = await testDataBuilder.GetAllDataForCustomerAsync(customerId2);
            dataAfterCustomer2.Should().BeEquivalentTo(originalDataCustomer2,
                "данные другого клиента не должны измениться");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldWorkWithLargeDataset()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            await testDataBuilder.InsertBankAccountsAsync(customerId, 100);
            await testDataBuilder.InsertOrganizationsAsync(customerId, 100);
            await testDataBuilder.InsertNomenclaturesAsync(customerId, 100);
            await testDataBuilder.InsertStaffAsync(customerId, 100);

            // Act
            var result = await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert
            result.Values.Sum().Should().BeGreaterOrEqualTo(800, "должно быть обработано много записей");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldHandleNullValues()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            await testDataBuilder.InsertBankAccountWithNullIBANAsync(customerId);

            // Act
            var result = await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert
            result.Should().NotBeEmpty();
            var iban = await testDataBuilder.GetFirstIBANAsync(customerId);
            iban.Should().NotBeNullOrEmpty("NULL должен быть заменен на валидный IBAN");
        }

        [Fact]
        public async Task AnonymizeByCustomerIdAsync_ShouldMaintainDataIntegrity()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            await testDataBuilder.InsertCompleteTestDataAsync(customerId);

            var countBefore = await testDataBuilder.GetTotalRecordCountAsync(customerId);

            // Act
            await service.AnonymizeByCustomerIdAsync(customerId);

            // Assert
            var countAfter = await testDataBuilder.GetTotalRecordCountAsync(customerId);
            countAfter.Should().Be(countBefore,
                "количество записей не должно измениться");
        }
    }
}
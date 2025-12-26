using Npgsql;

namespace DataAnonymization.Tests.Helpers
{
    /// <summary>
    /// Helper класс для создания и управления тестовыми данными в PostgreSQL
    /// </summary>
    public class TestDataBuilder
    {
        private readonly string connectionString;

        public TestDataBuilder(string connString)
        {
            connectionString = connString;
        }

        /// <summary>
        /// Вставляет полный набор тестовых данных для клиента (по 1 записи в каждую таблицу)
        /// </summary>
        public async Task InsertCompleteTestDataAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
                -- Bank Accounts
                INSERT INTO ""Global_C_BankAccounts"" (""Customer_ID"", ""IBAN"") 
                VALUES (@customerId, 'KZ000000000000000001');
                
                INSERT INTO ""Global_I_BankAccounts"" (""Customer_ID"", ""IBAN"") 
                VALUES (@customerId, 'KZ000000000000000002');

                -- Organizations
                INSERT INTO ""Global_C_Organizations"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, 'ООО Тест 1');
                
                INSERT INTO ""Global_I_Organizations"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, 'ООО Тест 2');

                -- Contractors
                INSERT INTO ""Global_C_Contractors"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, 'Контрагент 1');
                
                INSERT INTO ""Global_I_Contractors"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, 'Контрагент 2');

                -- Nomenclatures
                INSERT INTO ""Global_C_Nomenclatures"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, 'Товар (123)');
                
                INSERT INTO ""Global_I_Nomenclatures"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, 'Товар (456)');

                -- Construction Objects
                INSERT INTO ""Global_C_ConstructionObjects"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, 'Жилой дом');
                
                INSERT INTO ""Global_I_ConstructionObjects"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, 'Офисное здание');

                -- Fixed Assets
                INSERT INTO ""Global_C_FixedAssets"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, 'Компьютер с ИН 12345');
                
                INSERT INTO ""Global_I_FixedAssets"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, 'Принтер с ИН 67890');

                -- Divisions
INSERT INTO ""Global_C_Divisions"" (""Customer_ID"", ""Title"") 
            VALUES (@customerId, 'IT-департамент 1');
            
            INSERT INTO ""Global_I_Divisions"" (""Customer_ID"", ""Title"") 
            VALUES (@customerId, 'HR-департамент 2');

            -- Staff
            INSERT INTO ""Global_C_Staff"" (""Customer_ID"", ""Title"") 
            VALUES (@customerId, 'Иванов Иван Иванович');
            
            INSERT INTO ""Global_I_Staff"" (""Customer_ID"", ""Title"") 
            VALUES (@customerId, 'Петров Петр Петрович');

            -- Inventory Stocks
            INSERT INTO ""Global_I_InventoryStocks"" (""Customer_ID"", ""Title"") 
            VALUES (@customerId, 'Центральный склад');
        ";

            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@customerId", customerId);
            await cmd.ExecuteNonQueryAsync();
        }

        /// <summary>
        /// Вставляет указанное количество записей в таблицы банковских счетов
        /// </summary>
        public async Task InsertBankAccountsAsync(Guid customerId, int count)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            for (int i = 0; i < count; i++)
            {
                var sql = @"
                INSERT INTO ""Global_C_BankAccounts"" (""Customer_ID"", ""IBAN"") 
                VALUES (@customerId, @iban1);
                
                INSERT INTO ""Global_I_BankAccounts"" (""Customer_ID"", ""IBAN"") 
                VALUES (@customerId, @iban2);
            ";

                using var cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@iban1", $"KZ{i:D18}");
                cmd.Parameters.AddWithValue("@iban2", $"KZ{(i + 100000):D18}");
                await cmd.ExecuteNonQueryAsync();
            }
        }

        /// <summary>
        /// Вставляет записи в таблицы организаций
        /// </summary>
        public async Task InsertOrganizationsAsync(Guid customerId, int count)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            for (int i = 0; i < count; i++)
            {
                var sql = @"
                INSERT INTO ""Global_C_Organizations"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, @title1);
                
                INSERT INTO ""Global_I_Organizations"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, @title2);
            ";

                using var cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@title1", $"ООО Компания {i}");
                cmd.Parameters.AddWithValue("@title2", $"ЗАО Организация {i}");
                await cmd.ExecuteNonQueryAsync();
            }
        }

        /// <summary>
        /// Вставляет записи в таблицы контрагентов
        /// </summary>
        public async Task InsertContractorsAsync(Guid customerId, int count)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            for (int i = 0; i < count; i++)
            {
                var sql = @"
                INSERT INTO ""Global_C_Contractors"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, @title1);
                
                INSERT INTO ""Global_I_Contractors"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, @title2);
            ";

                using var cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@title1", $"Контрагент C_{i}");
                cmd.Parameters.AddWithValue("@title2", $"Контрагент I_{i}");
                await cmd.ExecuteNonQueryAsync();
            }
        }

        /// <summary>
        /// Вставляет записи в таблицы номенклатур
        /// </summary>
        public async Task InsertNomenclaturesAsync(Guid customerId, int count)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            for (int i = 0; i < count; i++)
            {
                var sql = @"
                INSERT INTO ""Global_C_Nomenclatures"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, @title1);
                
                INSERT INTO ""Global_I_Nomenclatures"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, @title2);
            ";

                using var cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@title1", $"Товар C ({100 + i})");
                cmd.Parameters.AddWithValue("@title2", $"Товар I ({200 + i})");
                await cmd.ExecuteNonQueryAsync();
            }
        }

        /// <summary>
        /// Вставляет записи в таблицы подразделений
        /// </summary>
        public async Task InsertDivisionsAsync(Guid customerId, int count)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            for (int i = 0; i < count; i++)
            {
                var sql = @"
                INSERT INTO ""Global_C_Divisions"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, @title1);
                
                INSERT INTO ""Global_I_Divisions"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, @title2);
            ";

                using var cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@title1", $"Отдел C_{i}");
                cmd.Parameters.AddWithValue("@title2", $"Отдел I_{i}");
                await cmd.ExecuteNonQueryAsync();
            }
        }

        /// <summary>
        /// Вставляет записи в таблицы сотрудников
        /// </summary>
        public async Task InsertStaffAsync(Guid customerId, int count)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var names = new[] { "Иванов", "Петров", "Сидоров", "Козлов", "Новиков", "Морозов", "Волков", "Соколов" };
            var firstNames = new[] { "Иван", "Петр", "Сергей", "Алексей", "Дмитрий", "Андрей", "Михаил", "Александр" };

            for (int i = 0; i < count; i++)
            {
                var sql = @"
                INSERT INTO ""Global_C_Staff"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, @title1);
                
                INSERT INTO ""Global_I_Staff"" (""Customer_ID"", ""Title"") 
                VALUES (@customerId, @title2);
            ";

                using var cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@title1",
                    $"{names[i % names.Length]} {firstNames[i % firstNames.Length]} Иванович_{i}");
                cmd.Parameters.AddWithValue("@title2",
                    $"{names[(i + 1) % names.Length]} {firstNames[(i + 1) % firstNames.Length]} Петрович_{i}");
                await cmd.ExecuteNonQueryAsync();
            }
        }

        /// <summary>
        /// Вставляет запись с NULL IBAN
        /// </summary>
        public async Task InsertBankAccountWithNullIBANAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"INSERT INTO ""Global_C_BankAccounts"" (""Customer_ID"", ""IBAN"") 
                   VALUES (@customerId, NULL)";

            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@customerId", customerId);
            await cmd.ExecuteNonQueryAsync();
        }

        // ========== МЕТОДЫ ДЛЯ ЧТЕНИЯ ДАННЫХ ==========

        /// <summary>
        /// Получает все IBAN для клиента
        /// </summary>
        public async Task<List<string>> GetAllIBANsAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
            SELECT ""IBAN"" FROM ""Global_C_BankAccounts"" WHERE ""Customer_ID"" = @customerId
            UNION ALL
            SELECT ""IBAN"" FROM ""Global_I_BankAccounts"" WHERE ""Customer_ID"" = @customerId
        ";

            var ibans = new List<string>();
            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@customerId", customerId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (!reader.IsDBNull(0))
                {
                    ibans.Add(reader.GetString(0));
                }
            }

            return ibans;
        }

        /// <summary>
        /// Получает первый IBAN для клиента
        /// </summary>
        public async Task<string> GetFirstIBANAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"SELECT ""IBAN"" FROM ""Global_C_BankAccounts"" 
                   WHERE ""Customer_ID"" = @customerId LIMIT 1";

            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@customerId", customerId);

            var result = await cmd.ExecuteScalarAsync();
            return result?.ToString() ?? string.Empty;
        }

        /// <summary>
        /// Получает все названия компаний для клиента
        /// </summary>
        public async Task<List<string>> GetAllCompanyNamesAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
            SELECT ""Title"" FROM ""Global_C_Organizations"" WHERE ""Customer_ID"" = @customerId
            UNION ALL
            SELECT ""Title"" FROM ""Global_I_Organizations"" WHERE ""Customer_ID"" = @customerId
            UNION ALL
            SELECT ""Title"" FROM ""Global_C_Contractors"" WHERE ""Customer_ID"" = @customerId
            UNION ALL
            SELECT ""Title"" FROM ""Global_I_Contractors"" WHERE ""Customer_ID"" = @customerId
        ";

            var names = new List<string>();
            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@customerId", customerId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (!reader.IsDBNull(0))
                {
                    names.Add(reader.GetString(0));
                }
            }

            return names;
        }

        /// <summary>
        /// Получает все номенклатуры для клиента
        /// </summary>
        public async Task<List<string>> GetAllNomenclaturesAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
            SELECT ""Title"" FROM ""Global_C_Nomenclatures"" WHERE ""Customer_ID"" = @customerId
            UNION ALL
            SELECT ""Title"" FROM ""Global_I_Nomenclatures"" WHERE ""Customer_ID"" = @customerId
        ";

            var nomenclatures = new List<string>();
            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@customerId", customerId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (!reader.IsDBNull(0))
                {
                    nomenclatures.Add(reader.GetString(0));
                }
            }

            return nomenclatures;
        }

        /// <summary>
        /// Получает все подразделения для клиента
        /// </summary>
        public async Task<List<string>> GetAllDivisionsAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
            SELECT ""Title"" FROM ""Global_C_Divisions"" WHERE ""Customer_ID"" = @customerId
            UNION ALL
            SELECT ""Title"" FROM ""Global_I_Divisions"" WHERE ""Customer_ID"" = @customerId
        ";

            var divisions = new List<string>();
            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@customerId", customerId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (!reader.IsDBNull(0))
                {
                    divisions.Add(reader.GetString(0));
                }
            }

            return divisions;
        }

        /// <summary>
        /// Получает все имена сотрудников для клиента
        /// </summary>
        public async Task<List<string>> GetAllStaffNamesAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
            SELECT ""Title"" FROM ""Global_C_Staff"" WHERE ""Customer_ID"" = @customerId
            UNION ALL
            SELECT ""Title"" FROM ""Global_I_Staff"" WHERE ""Customer_ID"" = @customerId
        ";

            var names = new List<string>();
            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@customerId", customerId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (!reader.IsDBNull(0))
                {
                    names.Add(reader.GetString(0));
                }
            }

            return names;
        }

        /// <summary>
        /// Получает все данные для клиента (для проверки неизменности)
        /// </summary>
        public async Task<Dictionary<string, List<string>>> GetAllDataForCustomerAsync(Guid customerId)
        {
            var data = new Dictionary<string, List<string>>();

            data["BankAccounts"] = await GetAllIBANsAsync(customerId);
            data["CompanyNames"] = await GetAllCompanyNamesAsync(customerId);
            data["Nomenclatures"] = await GetAllNomenclaturesAsync(customerId);
            data["Divisions"] = await GetAllDivisionsAsync(customerId);
            data["Staff"] = await GetAllStaffNamesAsync(customerId);

            return data;
        }

        /// <summary>
        /// Получает общее количество записей для клиента во всех таблицах
        /// </summary>
        public async Task<int> GetTotalRecordCountAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var tables = new[]
            {
            "Global_C_BankAccounts", "Global_I_BankAccounts",
            "Global_C_Organizations", "Global_I_Organizations",
            "Global_C_Contractors", "Global_I_Contractors",
            "Global_C_Nomenclatures", "Global_I_Nomenclatures",
            "Global_C_ConstructionObjects", "Global_I_ConstructionObjects",
            "Global_C_FixedAssets", "Global_I_FixedAssets",
            "Global_C_Divisions", "Global_I_Divisions",
            "Global_C_Staff", "Global_I_Staff",
            "Global_I_InventoryStocks"
        };

            int totalCount = 0;

            foreach (var table in tables)
            {
                var sql = $@"SELECT COUNT(*) FROM ""{table}"" WHERE ""Customer_ID"" = @customerId";

                using var cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@customerId", customerId);

                var count = await cmd.ExecuteScalarAsync();
                totalCount += Convert.ToInt32(count);
            }

            return totalCount;
        }

        /// <summary>
        /// Очищает все данные для клиента (для cleanup после тестов)
        /// </summary>
        public async Task DeleteAllDataForCustomerAsync(Guid customerId)
        {
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
            DELETE FROM ""Global_C_BankAccounts"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_I_BankAccounts"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_C_Organizations"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_I_Organizations"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_C_Contractors"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_I_Contractors"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_C_Nomenclatures"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_I_Nomenclatures"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_C_ConstructionObjects"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_I_ConstructionObjects"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_C_FixedAssets"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_I_FixedAssets"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_C_Divisions"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_I_Divisions"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_C_Staff"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_I_Staff"" WHERE ""Customer_ID"" = @customerId;
            DELETE FROM ""Global_I_InventoryStocks"" WHERE ""Customer_ID"" = @customerId;
        ";

            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@customerId", customerId);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
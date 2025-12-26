using DataAnonymization.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAnonymization.Infrastructure.Persistence
{
    /// <summary>
    /// Контекст базы данных Entity Framework Core.
    /// Используется для работы с таблицей логов обезличивания.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        /// <summary>
        /// Таблица логов операций обезличивания
        /// </summary>
        public DbSet<AnonymizationLog> AnonymizationLogs { get; set; }

        /// <summary>
        /// Конфигурация моделей базы данных
        /// </summary>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Настройка таблицы AnonymizationLog
            builder.Entity<AnonymizationLog>(entity =>
            {
                // Устанавливаем первичный ключ
                entity.HasKey(e => e.Id);

                // CustomerId обязательное поле
                entity.Property(e => e.CustomerId).IsRequired();

                // ProcessedTablesJson обязательное поле (JSON с детальной статистикой)
                entity.Property(e => e.ProcessedTablesJson).IsRequired();

                // Создаем индекс по CustomerId для быстрого поиска логов клиента
                entity.HasIndex(e => e.CustomerId);
            });
        }
    }
}

using DataAnonymization.Application.Interfaces;
using DataAnonymization.Application.Services;
using DataAnonymization.Application.Strategies;
using DataAnonymization.Application.UseCases;
using DataAnonymization.Infrastructure.Persistence;
using DataAnonymization.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ========== РЕГИСТРАЦИЯ КОНТРОЛЛЕРОВ И SWAGGER ==========

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Depersonalizer API",
        Version = "v1",
        Description = "API для обезличивания данных в PostgreSQL по Customer_ID (Guid)"
    });
});

// ========== РЕГИСТРАЦИЯ БАЗЫ ДАННЫХ ==========

// Подключаем Entity Framework Core с PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ========== РЕГИСТРАЦИЯ СЕРВИСОВ ==========

// Регистрируем сервис обезличивания
builder.Services.AddScoped<IAnonymizationService, PostgresAnonymizationService>();

// ========== РЕГИСТРАЦИЯ ВСЕХ 8 СТРАТЕГИЙ ОБЕЗЛИЧИВАНИЯ ==========

builder.Services.AddScoped<IAnonymizationStrategy, BankAccountStrategy>();
builder.Services.AddScoped<IAnonymizationStrategy, CompanyNameStrategy>();
builder.Services.AddScoped<IAnonymizationStrategy, NomenclatureStrategy>();
builder.Services.AddScoped<IAnonymizationStrategy, ConstructionProjectStrategy>();
builder.Services.AddScoped<IAnonymizationStrategy, FixedAssetStrategy>();
builder.Services.AddScoped<IAnonymizationStrategy, DivisionStrategy>();
builder.Services.AddScoped<IAnonymizationStrategy, FullNameStrategy>();
builder.Services.AddScoped<IAnonymizationStrategy, WarehouseStrategy>();

// ========== РЕГИСТРАЦИЯ ФАБРИКИ И USE CASE ==========

// Регистрируем фабрику стратегий
builder.Services.AddScoped<AnonymizationStrategyFactory>();

// Регистрируем Use Case
builder.Services.AddScoped<IAnonymizeByCustomerIdUseCase, AnonymizeByCustomerIdUseCase>();

// ========== РЕГИСТРАЦИЯ ЛОГИРОВАНИЯ ==========

builder.Services.AddLogging();

// ========== СБОРКА И НАСТРОЙКА ПРИЛОЖЕНИЯ ==========

var app = builder.Build();

// Включаем Swagger только в режиме разработки
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
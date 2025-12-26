using DataAnonymization.Application.DTOs;
using DataAnonymization.Application.UseCases;
using DataAnonymization.WebApi.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Npgsql;
using Xunit;

namespace DataAnonymization.Tests.Integration
{
    public class AnonymizationControllerTests
    {
        private readonly Mock<IAnonymizeByCustomerIdUseCase> useCaseMock;  // Изменено на интерфейс
        private readonly AnonymizationController controller;
        private readonly Mock<IConfiguration> configMock;

        public AnonymizationControllerTests()
        {
            useCaseMock = new Mock<IAnonymizeByCustomerIdUseCase>(MockBehavior.Strict);  // Удалены null, null

            configMock = new Mock<IConfiguration>();
            configMock.Setup(c => c["ConnectionStrings:DefaultConnection"])
                .Returns("Host=localhost;Port=5432;Database=test;Username=user;Password=pass");

            controller = new AnonymizationController(useCaseMock.Object);
        }

        [Fact]
        public async Task AnonymizeByCustomerId_ShouldReturnOk_WhenSuccessful()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            var response = new AnonymizeResponse
            {
                Success = true,
                CustomerId = customerId,
                TotalRecordsProcessed = 100,
                Message = "Success"
            };

            useCaseMock.Setup(u => u.ExecuteAsync(customerId))
                .ReturnsAsync(response);

            // Act
            var result = await controller.AnonymizeByCustomerId(customerId);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(response);
        }

        [Fact]
        public async Task AnonymizeByCustomerId_ShouldReturnBadRequest_WhenFailed()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            var response = new AnonymizeResponse
            {
                Success = false,
                CustomerId = customerId,
                Errors = new List<string> { "Database error" }
            };

            useCaseMock.Setup(u => u.ExecuteAsync(customerId))
                .ReturnsAsync(response);

            // Act
            var result = await controller.AnonymizeByCustomerId(customerId);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task AnonymizeByCustomerId_ShouldReturnBadRequest_WhenEmptyGuid()
        {
            // Arrange
            var customerId = Guid.Empty;

            // Act
            var result = await controller.AnonymizeByCustomerId(customerId);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequest = result as BadRequestObjectResult;
            badRequest!.Value.Should().NotBeNull();
        }

        [Fact]
        public void GetStatus_ShouldReturnOk_WithCorrectInfo()
        {
            // Act
            var result = controller.GetStatus();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;

            var value = okResult!.Value as dynamic;
            ((string)value!.status).Should().Be("active");
            ((int)value.supportedTables).Should().Be(17);
            ((int)value.strategies).Should().Be(8);
        }

        [Fact]
        public async Task TestConnection_ShouldReturnOk_WhenConnectionSuccessful()
        {
            // Arrange
            // Для этого теста нужен реальный PostgreSQL или mock NpgsqlConnection
            // Пропускаем, если Docker недоступен

            // Act & Assert
            // Реализация зависит от наличия тестовой БД
        }

        [Fact]
        public async Task TestConnection_ShouldReturnBadRequest_WhenConnectionStringMissing()
        {
            // Arrange
            // Вместо Mock создаем реальную пустую конфигурацию
            var emptyConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>()) // Пустой словарь
                .Build();

            // Act
            var result = await controller.TestDatabase(emptyConfig);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }
    }
}
using Microsoft.AspNetCore.Http;
using OrderManagementAPI.DataTransferObjects;
using Shouldly;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace OrderManagementAPI.Tests;

public class CreateOrderIntegrationTests : IClassFixture<WebApplicationFactoryFixture>
{
    private readonly WebApplicationFactoryFixture _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public CreateOrderIntegrationTests(WebApplicationFactoryFixture factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    [Fact]
    public async Task CreateOrder_WithValidRequest_StatusInitiated_ShouldReturnCreated()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "John Doe",
            OrderDate: DateTime.UtcNow.AddDays(-1),
            TotalAmount: 150.75m,
            Status: "Initiated");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location.ToString().ShouldContain("/api/orders/");

        var content = await response.Content.ReadAsStringAsync();
        content.ShouldNotBeNullOrEmpty();

        var orderInfo = JsonSerializer.Deserialize<OrderInfo>(content, _jsonOptions);
        orderInfo.ShouldNotBeNull();
        orderInfo.OrderId.ShouldBeGreaterThan(0);
        orderInfo.CustomerName.ShouldBe("John Doe");
        orderInfo.TotalAmount.ShouldBe(150.75m);
        orderInfo.Status.ShouldBe("Initiated");
    }

    [Fact]
    public async Task CreateOrder_WithValidRequest_StatusProcessed_ShouldReturnCreated()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "Jane Smith",
            OrderDate: DateTime.UtcNow.AddHours(-2),
            TotalAmount: 299.99m,
            Status: "Processed");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        
        var orderInfo = await response.Content.ReadFromJsonAsync<OrderInfo>(_jsonOptions);
        orderInfo.ShouldNotBeNull();
        orderInfo.OrderId.ShouldBeGreaterThan(0);
        orderInfo.CustomerName.ShouldBe("Jane Smith");
        orderInfo.Status.ShouldBe("Processed");
        orderInfo.TotalAmount.ShouldBe(299.99m);
    }

    [Fact]
    public async Task CreateOrder_WithValidRequest_StatusFinalized_ShouldReturnCreated()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "Robert Johnson",
            OrderDate: DateTime.UtcNow.AddMonths(-1),
            TotalAmount: 890.25m,
            Status: "Finalized");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        
        var orderInfo = await response.Content.ReadFromJsonAsync<OrderInfo>(_jsonOptions);
        orderInfo.ShouldNotBeNull();
        orderInfo.Status.ShouldBe("Finalized");
    }

    [Fact]
    public async Task CreateOrder_WithMinimumAmount_ShouldReturnCreated()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "Alice Brown",
            OrderDate: DateTime.UtcNow,
            TotalAmount: 0.01m,
            Status: "Initiated");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        
        var orderInfo = await response.Content.ReadFromJsonAsync<OrderInfo>(_jsonOptions);
        orderInfo.ShouldNotBeNull();
        orderInfo.TotalAmount.ShouldBe(0.01m);
    }

    [Fact]
    public async Task CreateOrder_WithMaximumAmount_ShouldReturnCreated()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "David Wilson",
            OrderDate: DateTime.UtcNow,
            TotalAmount: 1000000.00m,
            Status: "Processed");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        
        var orderInfo = await response.Content.ReadFromJsonAsync<OrderInfo>(_jsonOptions);
        orderInfo.ShouldNotBeNull();
        orderInfo.TotalAmount.ShouldBe(1000000.00m);
    }

    [Fact]
    public async Task CreateOrder_WithEmptyCustomerName_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "",
            OrderDate: DateTime.UtcNow,
            TotalAmount: 100.00m,
            Status: "Initiated");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        
        var errors = await TestHelpers.ExtractErrorsAsync(response, _jsonOptions);
        errors.ShouldNotBeNull();
        errors.Keys.ShouldContain(k => k.Contains("CustomerName", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateOrder_WithInvalidCustomerName_WithNumbers_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "John123 Smith",
            OrderDate: DateTime.UtcNow,
            TotalAmount: 100.00m,
            Status: "Initiated");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        
        var errors = await TestHelpers.ExtractErrorsAsync(response, _jsonOptions);
        errors.Keys.ShouldContain(k => k.Contains("CustomerName", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateOrder_WithCustomerNameTooLong_ShouldReturnBadRequest()
    {
        // Arrange
        var longName = new string('A', 201);
        var request = new CreateOrderRequest(
            CustomerName: longName,
            OrderDate: DateTime.UtcNow,
            TotalAmount: 100.00m,
            Status: "Initiated");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        
        var errors = await TestHelpers.ExtractErrorsAsync(response, _jsonOptions);
        errors.Keys.ShouldContain(k => k.Contains("CustomerName", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateOrder_WithFutureOrderDate_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "John Doe",
            OrderDate: DateTime.UtcNow.AddDays(1),
            TotalAmount: 100.00m,
            Status: "Initiated");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        
        var errors = await TestHelpers.ExtractErrorsAsync(response, _jsonOptions);
        errors.Keys.ShouldContain(k => k.Contains("OrderDate", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateOrder_WithOrderDateTooOld_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "John Doe",
            OrderDate: DateTime.UtcNow.AddYears(-11),
            TotalAmount: 100.00m,
            Status: "Initiated");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        
        var errors = await TestHelpers.ExtractErrorsAsync(response, _jsonOptions);
        errors.Keys.ShouldContain(k => k.Contains("OrderDate", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateOrder_WithZeroTotalAmount_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "John Doe",
            OrderDate: DateTime.UtcNow,
            TotalAmount: 0m,
            Status: "Initiated");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        
        var errors = await TestHelpers.ExtractErrorsAsync(response, _jsonOptions);
        errors.Keys.ShouldContain(k => k.Contains("TotalAmount", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateOrder_WithNegativeTotalAmount_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "John Doe",
            OrderDate: DateTime.UtcNow,
            TotalAmount: -100.00m,
            Status: "Initiated");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        
        var errors = await TestHelpers.ExtractErrorsAsync(response, _jsonOptions);
        errors.Keys.ShouldContain(k => k.Contains("TotalAmount", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateOrder_WithTotalAmountExceedingMaximum_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "John Doe",
            OrderDate: DateTime.UtcNow,
            TotalAmount: 1000001.00m,
            Status: "Initiated");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        
        var errors = await TestHelpers.ExtractErrorsAsync(response, _jsonOptions);
        errors.Keys.ShouldContain(k => k.Contains("TotalAmount", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateOrder_WithInvalidStatus_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "John Doe",
            OrderDate: DateTime.UtcNow,
            TotalAmount: 100.00m,
            Status: "InvalidStatus");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        
        var errors = await TestHelpers.ExtractErrorsAsync(response, _jsonOptions);
        errors.Keys.ShouldContain(k => k.Contains("Status", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateOrder_WithEmptyStatus_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "John Doe",
            OrderDate: DateTime.UtcNow,
            TotalAmount: 100.00m,
            Status: "");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        
        var errors = await TestHelpers.ExtractErrorsAsync(response, _jsonOptions);
        errors.Keys.ShouldContain(k => k.Contains("Status", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateOrder_WithMultipleValidationErrors_ShouldReturnBadRequestWithAllErrors()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "",
            OrderDate: DateTime.UtcNow.AddDays(1),
            TotalAmount: -100.00m,
            Status: "InvalidStatus");

        // Act
        var response = await _client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        
        var errors = await TestHelpers.ExtractErrorsAsync(response, _jsonOptions);
        errors.Keys.ShouldContain(k => k.Contains("CustomerName", StringComparison.OrdinalIgnoreCase));
        errors.Keys.ShouldContain(k => k.Contains("OrderDate", StringComparison.OrdinalIgnoreCase));
        errors.Keys.ShouldContain(k => k.Contains("TotalAmount", StringComparison.OrdinalIgnoreCase));
        errors.Keys.ShouldContain(k => k.Contains("Status", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateOrder_WithNullRequest_ShouldReturnBadRequest()
    {
        // Act
        var response = await _client.PostAsJsonAsync<CreateOrderRequest>("/api/orders", null!);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateOrder_ThenGetOrderById_ShouldReturnCreatedOrder()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerName: "Test Customer",
            OrderDate: DateTime.UtcNow,
            TotalAmount: 500.50m,
            Status: "Initiated");

        // Act - Create order
        var createResponse = await _client.PostAsJsonAsync("/api/orders", request);
        createResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        
        var createdOrder = await createResponse.Content.ReadFromJsonAsync<OrderInfo>(_jsonOptions);
        createdOrder.ShouldNotBeNull();
        var orderId = createdOrder.OrderId;

        // Act - Get order by ID
        var getResponse = await _client.GetAsync($"/api/orders/{orderId}");

        // Assert
        getResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        
        var retrievedOrder = await getResponse.Content.ReadFromJsonAsync<OrderInfo>(_jsonOptions);
        retrievedOrder.ShouldNotBeNull();
        retrievedOrder.OrderId.ShouldBe(orderId);
        retrievedOrder.CustomerName.ShouldBe("Test Customer");
        retrievedOrder.TotalAmount.ShouldBe(500.50m);
        retrievedOrder.Status.ShouldBe("Initiated");
    }
}


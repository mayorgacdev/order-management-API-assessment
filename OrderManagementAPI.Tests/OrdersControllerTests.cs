using Moq;
using OrderManagementAPI.Controllers;
using OrderManagementAPI.Services;

namespace OrderManagementAPI.Tests;

/// <summary>
/// Unit tests for OrdersController
/// 
/// IMPORTANT: You need to write tests for the REFACTORED controller, 
/// not the original poorly-written one!
/// 
/// Your refactored controller should use:
/// - IOrderRepository (or any abstraction you decide to use for the data access. - injected via DI)
/// - INotificationService (injected via DI and already provided)
/// 
/// In your tests, you should MOCK both dependencies.
/// </summary>
public class OrdersControllerTests
{
    private readonly Mock<INotificationService> _notificationServiceMock;
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _notificationServiceMock = new Mock<INotificationService>();
        _controller = new OrdersController(_notificationServiceMock.Object);
    }

    // TODO: Write a unit test for the Create endpoint using mocks for external dependencies (data access abstraction and notification service)
    // 
    // Test Name: CreateOrder_WhenOrderIsCreated_SendsNotification
    // 
    // This test should verify that when an order is successfully created,
    // result type is OkObjectResult
    // the notification service is called to send a confirmation.
    // order ID is set correctly
    //
    // Steps to implement:
    // 1. Create a mock for IOrderRepository or any abstraction you decide to use for data access
    //    - Setup CreateAsync method to return an order ID (e.g., 1)
    // 
    // 2. Create a mock for INotificationService (already provided)
    //    - Setup SendOrderConfirmationAsync to return true (todo)
    // 
    // 3. Call the OrdersController.Create(order)
    //
    // 4. Asserts:
    //    - Result is OkObjectResult or CreatedAtActionResult
    //    - Verify that the notification service was called ONCE
    //    - Verify that the order ID is set correctly
    //
    [Fact]
    public async Task? CreateOrder_WhenOrderIsCreated_SendsNotification()
    {
        // Arrange
        // This assumes you have an IOrderRepository interface for data access and a CreateAsync method 
        // if you named it differently, adjust accordingly.
        // TODO: Setup IOrderRepository.CreateAsync to return an order ID (e.g., 1) 
        // TODO: Setup INotificationService.SendOrderConfirmationAsync to return true

        // Act
        // TODO: Test the OrdersController.Create(order)

        // Assert
        // TODO: Add your assertions here
        throw new NotImplementedException("Remove this line when test is implemented");
    }


}


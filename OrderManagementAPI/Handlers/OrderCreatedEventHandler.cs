using MediatR;
using OrderManagementAPI.Events;
using OrderManagementAPI.Services;

namespace OrderManagementAPI.Handlers;

/// <summary>
/// Handler that processes the order created event and sends the notification
/// </summary>
public class OrderCreatedEventHandler : INotificationHandler<OrderCreatedEvent>
{
    private readonly INotificationService _notificationService;
    private readonly ILogger<OrderCreatedEventHandler> _logger;

    public OrderCreatedEventHandler(
        INotificationService notificationService,
        ILogger<OrderCreatedEventHandler> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Processing order created event. OrderId: {OrderId}, Customer: {CustomerName}",
                notification.OrderId,
                notification.CustomerName);

            var success = await _notificationService.SendOrderConfirmationAsync(
                notification.CustomerName,
                notification.OrderId,
                notification.TotalAmount);

            if (success)
            {
                _logger.LogInformation(
                    "Order confirmation notification sent successfully for order {OrderId}",
                    notification.OrderId);
            }
            else
            {
                _logger.LogWarning(
                    "Failed to send order confirmation notification for order {OrderId}",
                    notification.OrderId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error processing order created event. OrderId: {OrderId}",
                notification.OrderId);
            // I don't throw the exception so the event doesn't fail the order creation
            // In a more robust system, I could implement a retry system or message queue
        }
    }
}


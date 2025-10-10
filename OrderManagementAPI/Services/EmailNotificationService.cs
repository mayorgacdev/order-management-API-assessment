namespace OrderManagementAPI.Services;

/// <summary>
/// Email notification service implementation
/// This is a working service that simulates sending email notifications
/// </summary>
public class EmailNotificationService : INotificationService
{
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(ILogger<EmailNotificationService> logger)
    {
        _logger = logger;
    }

    public async Task<bool> SendOrderConfirmationAsync(string customerName, int orderId, decimal totalAmount)
    {
        // Simulate email sending delay
        await Task.Delay(100);

        // In a real application, this would send an actual email
        _logger.LogInformation(
            "Order confirmation sent to {CustomerName} for Order #{OrderId} - Amount: ${TotalAmount}",
            customerName, orderId, totalAmount);

        // Simulate successful send
        return true;
    }
}
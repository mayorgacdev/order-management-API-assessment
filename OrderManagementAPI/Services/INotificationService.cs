namespace OrderManagementAPI.Services;

/// <summary>
/// Service for sending notifications
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Sends an order confirmation notification
    /// </summary>
    /// <param name="customerName">Name of the customer</param>
    /// <param name="orderId">ID of the order</param>
    /// <param name="totalAmount">Total amount of the order</param>
    /// <returns>True if notification was sent successfully</returns>
    Task<bool> SendOrderConfirmationAsync(string customerName, int orderId, decimal totalAmount);
}
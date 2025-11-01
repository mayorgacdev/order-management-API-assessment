using MediatR;

namespace OrderManagementAPI.Events;

public record OrderCreatedEvent(
    int OrderId,
    string CustomerName,
    decimal TotalAmount,
    string Status,
    DateTime OrderDate) : INotification;


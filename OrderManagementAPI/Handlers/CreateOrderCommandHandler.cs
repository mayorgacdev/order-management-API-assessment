using Ardalis.Result;
using MediatR;
using OrderManagementAPI.Commands;
using OrderManagementAPI.DataTransferObjects;
using OrderManagementAPI.Events;
using OrderManagementAPI.Interfaces;

namespace OrderManagementAPI.Handlers;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Result<OrderInfo>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMediator _mediator;
    private readonly ILogger<CreateOrderCommandHandler> _logger;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IMediator mediator,
        ILogger<CreateOrderCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _mediator = mediator;
        _logger = logger;
    }

    public async Task<Result<OrderInfo>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Creating order for customer: {CustomerName}", request.OrderRequest.CustomerName);

            var orderId = await _orderRepository.CreateOrderAsync(request.OrderRequest);

            if (orderId <= 0)
            {
                _logger.LogError("Error creating order. Invalid OrderId: {OrderId}", orderId);
                return Result<OrderInfo>.Error("Error creating order in database.");
            }

            var orderInfo = new OrderInfo(
                orderId,
                request.OrderRequest.CustomerName,
                request.OrderRequest.OrderDate,
                request.OrderRequest.TotalAmount,
                request.OrderRequest.Status);

            var orderCreatedEvent = new OrderCreatedEvent(
                orderId,
                request.OrderRequest.CustomerName,
                request.OrderRequest.TotalAmount,
                request.OrderRequest.Status,
                request.OrderRequest.OrderDate);

            await _mediator.Publish(orderCreatedEvent, cancellationToken);

            _logger.LogInformation("Order created successfully. OrderId: {OrderId}", orderId);

            return Result<OrderInfo>.Success(orderInfo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating order for customer: {CustomerName}",
                request.OrderRequest.CustomerName);
            return Result<OrderInfo>.Error($"Unexpected error creating order: {ex.Message}");
        }
    }
}


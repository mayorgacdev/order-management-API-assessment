using Ardalis.Result;
using MediatR;
using OrderManagementAPI.DataTransferObjects;
using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Queries;

namespace OrderManagementAPI.Handlers;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, Result<OrderInfo>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<GetOrderByIdQueryHandler> _logger;

    public GetOrderByIdQueryHandler(
        IOrderRepository orderRepository,
        ILogger<GetOrderByIdQueryHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task<Result<OrderInfo>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogDebug("Retrieving order with ID: {OrderId}", request.OrderId);

            var order = await _orderRepository.GetOrderByIdAsync(request.OrderId);

            if (order == null)
            {
                _logger.LogWarning("Order with ID {OrderId} not found", request.OrderId);
                return Result<OrderInfo>.NotFound();
            }

            _logger.LogInformation("Successfully retrieved order with ID: {OrderId}", request.OrderId);

            return Result<OrderInfo>.Success(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order with ID: {OrderId}", request.OrderId);
            return Result<OrderInfo>.Error($"Error retrieving order: {ex.Message}");
        }
    }
}


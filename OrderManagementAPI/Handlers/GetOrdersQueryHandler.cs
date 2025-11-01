using Ardalis.Result;
using MediatR;
using OrderManagementAPI.DataTransferObjects;
using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Queries;

namespace OrderManagementAPI.Handlers;

public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, Result<PagedOrderResult>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<GetOrdersQueryHandler> _logger;

    public GetOrdersQueryHandler(
        IOrderRepository orderRepository,
        ILogger<GetOrdersQueryHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task<Result<PagedOrderResult>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var queryRequest = request.QueryRequest;

            // Normalize pagination
            var pageNumber = queryRequest.PageNumber < 1 ? 1 : queryRequest.PageNumber;
            var pageSize = queryRequest.PageSize < 1 ? 10 :
                          queryRequest.PageSize > 100 ? 100 : queryRequest.PageSize;

            // Normalize query request with corrected pagination
            var normalizedQuery = queryRequest with
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            _logger.LogDebug(
                "Searching orders with filters: OrderId={OrderId}, CustomerName={CustomerName}, Status={Status}, PageNumber={PageNumber}, PageSize={PageSize}",
                queryRequest.OrderId,
                queryRequest.CustomerName,
                queryRequest.Status,
                pageNumber,
                pageSize);

            // Get total count for pagination metadata
            var totalCount = await _orderRepository.GetTotalCountAsync(normalizedQuery);

            // Get paginated orders
            var orders = await _orderRepository.GetAllOrdersAsync(normalizedQuery);
            var ordersList = orders.ToList();

            // Calculate pagination metadata
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            var hasPreviousPage = pageNumber > 1;
            var hasNextPage = pageNumber < totalPages;

            var pagedResult = new PagedOrderResult(
                Data: ordersList,
                PageNumber: pageNumber,
                PageSize: pageSize,
                TotalCount: totalCount,
                TotalPages: totalPages,
                HasPreviousPage: hasPreviousPage,
                HasNextPage: hasNextPage);

            _logger.LogInformation(
                "Retrieved {Count} orders out of {TotalCount} (Page {PageNumber} of {TotalPages})",
                ordersList.Count,
                totalCount,
                pageNumber,
                totalPages);

            return Result<PagedOrderResult>.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders with query: {QueryRequest}", request.QueryRequest);
            return Result<PagedOrderResult>.Error($"Error retrieving orders: {ex.Message}");
        }
    }
}


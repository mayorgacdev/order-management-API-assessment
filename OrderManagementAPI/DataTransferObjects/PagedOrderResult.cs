namespace OrderManagementAPI.DataTransferObjects;

public record PagedOrderResult(
    IEnumerable<OrderInfo> Data,
    int PageNumber,
    int PageSize,
    int TotalCount,
    int TotalPages,
    bool HasPreviousPage,
    bool HasNextPage);


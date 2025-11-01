namespace OrderManagementAPI.DataTransferObjects;

public record OrderInfo(
    int OrderId,
    string CustomerName,
    DateTime OrderDate,
    decimal TotalAmount,
    string Status);

public record CreateOrderRequest(
    string CustomerName,
    DateTime OrderDate,
    decimal TotalAmount,
    string Status);

public record QueryOrderRequest(
    int? OrderId,
    string? CustomerName,
    DateTime? OrderDateFrom,
    DateTime? OrderDateTo,
    decimal? MinTotalAmount,
    decimal? MaxTotalAmount,
    string? Status,
    int PageNumber = 1,
    int PageSize = 10);

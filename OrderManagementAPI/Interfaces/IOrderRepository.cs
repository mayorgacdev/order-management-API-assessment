using System;
using OrderManagementAPI.DataTransferObjects;

namespace OrderManagementAPI.Interfaces;

public interface IOrderRepository
{
    public Task<IEnumerable<OrderInfo>> GetAllOrdersAsync(QueryOrderRequest? queryRequest = null);
    public Task<OrderInfo?> GetOrderByIdAsync(int orderId);
    public Task<int> CreateOrderAsync(CreateOrderRequest order);
    public Task<int> GetTotalCountAsync(QueryOrderRequest queryRequest);
}

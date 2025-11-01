using Ardalis.Result;
using MediatR;
using OrderManagementAPI.DataTransferObjects;

namespace OrderManagementAPI.Commands;

public record CreateOrderCommand(CreateOrderRequest OrderRequest) : IRequest<Result<OrderInfo>>;


using Ardalis.Result;
using MediatR;
using OrderManagementAPI.DataTransferObjects;

namespace OrderManagementAPI.Queries;

public record GetOrderByIdQuery(int OrderId) : IRequest<Result<OrderInfo>>;

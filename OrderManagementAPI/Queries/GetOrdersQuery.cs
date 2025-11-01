using Ardalis.Result;
using MediatR;
using OrderManagementAPI.DataTransferObjects;

namespace OrderManagementAPI.Queries;

public record GetOrdersQuery(QueryOrderRequest QueryRequest) : IRequest<Result<PagedOrderResult>>;


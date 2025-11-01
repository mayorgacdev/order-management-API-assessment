using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderManagementAPI.Commands;
using OrderManagementAPI.DataTransferObjects;
using System.Linq;

namespace OrderManagementAPI.Extensions;

public static class OrderEndpointsExtensions
{
    public static void MapOrderEndpoints(this WebApplication app)
    {
        app.MapGet("/api/orders", async (
            IMediator mediator,
            [AsParameters] QueryOrderRequest queryRequest) =>
        {
            var query = new Queries.GetOrdersQuery(queryRequest);
            var result = await mediator.Send(query);

            if (!result.IsSuccess)
            {
                return Results.BadRequest(result.ToErrorResponse("Error retrieving orders"));
            }

            return Results.Ok(result.Value);
        });

        app.MapGet("/api/orders/{id}", async (
            int id,
            IMediator mediator) =>
        {
            var query = new Queries.GetOrderByIdQuery(id);
            var result = await mediator.Send(query);

            return result.ToOkOrNotFound("Order not found");
        });

        app.MapPost("/api/orders", async (
            CreateOrderRequest orderRequest,
            IMediator mediator) =>
        {
            var command = new CreateOrderCommand(orderRequest);
            var result = await mediator.Send(command);

            if (!result.IsSuccess)
            {
                return Results.BadRequest(result.ToErrorResponse("Error creating order"));
            }

            return Results.Created($"/api/orders/{result.Value.OrderId}", result.Value);
        });
    }
}
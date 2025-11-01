using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OrderManagementAPI.Extensions;
using OrderManagementAPI.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<SqliteStoreOptions>(builder.Configuration.GetSection("SqliteStore"));
builder.Services.AddOrderManagementServices(builder.Configuration);
builder.Services.AddProblemDetails();

var app = builder.Build();

app.InitializeDatabase();

app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
        var exception = exceptionHandlerPathFeature?.Error;
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

        ProblemDetails problemDetails;

        if (exception is ValidationException validationException)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/problem+json";

            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());

            problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation error",
                Detail = "One or more validation errors occurred",
                Instance = exceptionHandlerPathFeature?.Path,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1"
            };

            problemDetails.Extensions.Add("errors", errors);

            logger.LogWarning(exception, "Validation error occurred. Path: {Path}", exceptionHandlerPathFeature?.Path);
        }
        else
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";

            problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An error occurred while processing your request",
                Detail = exception?.Message,
                Instance = exceptionHandlerPathFeature?.Path,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1"
            };

            if (app.Environment.IsDevelopment())
            {
                problemDetails.Extensions.Add("exception", exception?.ToString());
                problemDetails.Extensions.Add("stackTrace", exception?.StackTrace);
            }

            logger.LogError(exception, "An unhandled exception occurred. Path: {Path}", exceptionHandlerPathFeature?.Path);
        }

        await context.Response.WriteAsJsonAsync(problemDetails);
    });
});

app.MapOrderEndpoints();
app.Run();

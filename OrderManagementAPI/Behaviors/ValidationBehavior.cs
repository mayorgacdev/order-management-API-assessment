using Ardalis.Result;
using FluentValidation;
using MediatR;

namespace OrderManagementAPI.Behaviors;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
    private readonly ILogger<ValidationBehavior<TRequest, TResponse>> _logger;

    public ValidationBehavior(
        IEnumerable<IValidator<TRequest>> validators,
        ILogger<ValidationBehavior<TRequest, TResponse>> logger)
    {
        _validators = validators;
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            _logger.LogDebug("No validators found for {RequestType}", typeof(TRequest).Name);
            return await next();
        }

        _logger.LogDebug("Validating {RequestType} with {ValidatorCount} validators",
            typeof(TRequest).Name, _validators.Count());

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .Where(r => !r.IsValid)
            .SelectMany(r => r.Errors)
            .ToList();

        if (failures.Any())
        {
            _logger.LogWarning(
                "Validation failed for {RequestType}. Errors: {ErrorCount}",
                typeof(TRequest).Name,
                failures.Count);

            if (typeof(TResponse).IsGenericType &&
                typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
            {
                var validationErrors = failures.Select(f => $"{f.PropertyName}: {f.ErrorMessage}").ToArray();
                var genericArg = typeof(TResponse).GetGenericArguments()[0];
                var resultType = typeof(Result<>).MakeGenericType(genericArg);

                var errorMethod = resultType.GetMethod("Error", new[] { typeof(string[]) });
                if (errorMethod != null)
                {
                    var errorResult = errorMethod.Invoke(null, new object[] { validationErrors });
                    return (TResponse)errorResult!;
                }
            }

            throw new ValidationException(failures);
        }

        _logger.LogDebug("Validation successful for {RequestType}", typeof(TRequest).Name);
        return await next();
    }
}


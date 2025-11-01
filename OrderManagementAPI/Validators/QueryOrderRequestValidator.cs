using FluentValidation;
using OrderManagementAPI.DataTransferObjects;

namespace OrderManagementAPI.Validators;

public class QueryOrderRequestValidator : AbstractValidator<QueryOrderRequest>
{
    public QueryOrderRequestValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0.")
            .LessThanOrEqualTo(10000)
            .WithMessage("Page number cannot exceed 10,000.");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .WithMessage("Page size must be greater than 0.")
            .LessThanOrEqualTo(100)
            .WithMessage("Page size cannot exceed 100.");

        RuleFor(x => x.CustomerName)
            .MaximumLength(200)
            .WithMessage("Customer name filter cannot exceed 200 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.CustomerName));

        RuleFor(x => x.OrderDateFrom)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Order date from cannot be in the future.")
            .When(x => x.OrderDateFrom.HasValue);

        RuleFor(x => x.OrderDateTo)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Order date to cannot be in the future.")
            .When(x => x.OrderDateTo.HasValue);

        RuleFor(x => x)
            .Must(x => !x.OrderDateFrom.HasValue || !x.OrderDateTo.HasValue || x.OrderDateFrom <= x.OrderDateTo)
            .WithMessage("Order date from must be less than or equal to order date to.")
            .WithName("OrderDateRange");

        RuleFor(x => x.MinTotalAmount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Minimum total amount must be greater than or equal to 0.")
            .When(x => x.MinTotalAmount.HasValue);

        RuleFor(x => x.MaxTotalAmount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Maximum total amount must be greater than or equal to 0.")
            .When(x => x.MaxTotalAmount.HasValue);

        RuleFor(x => x)
            .Must(x => !x.MinTotalAmount.HasValue || !x.MaxTotalAmount.HasValue || x.MinTotalAmount <= x.MaxTotalAmount)
            .WithMessage("Minimum total amount must be less than or equal to maximum total amount.")
            .WithName("TotalAmountRange");

        RuleFor(x => x.Status)
            .Must(status => string.IsNullOrWhiteSpace(status) || new[] { "Initiated", "Processed", "Finalized" }.Contains(status))
            .WithMessage("Status must be one of the following: Initiated, Processed, Finalized.")
            .When(x => !string.IsNullOrWhiteSpace(x.Status));

        RuleFor(x => x.OrderId)
            .GreaterThan(0)
            .WithMessage("Order ID must be greater than 0.")
            .When(x => x.OrderId.HasValue);
    }
}


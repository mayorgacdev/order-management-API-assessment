using FluentValidation;
using OrderManagementAPI.DataTransferObjects;

namespace OrderManagementAPI.Validators;

public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .WithMessage("Customer name is required.")
            .MaximumLength(200)
            .WithMessage("Customer name cannot exceed 200 characters.")
            .Matches(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$")
            .WithMessage("Customer name can only contain letters and spaces.");

        RuleFor(x => x.OrderDate)
            .NotEmpty()
            .WithMessage("Order date is required.")
            .Must(date => date <= DateTime.UtcNow)
            .WithMessage("Order date cannot be in the future.")
            .Must(date => date >= DateTime.UtcNow.AddYears(-10))
            .WithMessage("Order date cannot be more than 10 years ago.");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0)
            .WithMessage("Total amount must be greater than zero.")
            .LessThanOrEqualTo(1000000)
            .WithMessage("Total amount cannot exceed 1,000,000.");

        RuleFor(x => x.Status)
            .NotEmpty()
            .WithMessage("Order status is required.")
            .Must(status => new[] { "Initiated", "Processed", "Finalized" }.Contains(status))
            .WithMessage("Status must be one of the following: Initiated, Processed, Finalized.");
    }
}


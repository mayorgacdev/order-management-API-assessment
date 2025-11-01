using FluentValidation;
using OrderManagementAPI.Commands;

namespace OrderManagementAPI.Validators;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.OrderRequest)
            .NotNull()
            .WithMessage("Order request is required.")
            .SetValidator(new CreateOrderRequestValidator());
    }
}


using FluentValidation;
using SupplyChain.Application.Features.Transfers.Commands;

namespace SupplyChain.Application.Features.Transfers.Validators;

public class CreateTransferCommandValidator : AbstractValidator<CreateTransferCommand>
{
    public CreateTransferCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.SourceWarehouseId).NotEmpty();
        RuleFor(x => x.DestWarehouseId).NotEmpty()
            .NotEqual(x => x.SourceWarehouseId).WithMessage("Destination must differ from source.");
        RuleFor(x => x.Quantity).GreaterThan(0);
    }
}

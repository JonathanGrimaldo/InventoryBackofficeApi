using FluentValidation;
using InventoryBackoffice.Application.Inventory.Dtos;

namespace InventoryBackoffice.Application.Inventory.Validators
{
    public sealed class AdjustStockValidator : AbstractValidator<AdjustStockRequest>
    {

        public AdjustStockValidator()
        {
            RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("ProductId must be greater than zero.");

            RuleFor(x => x.LocationId)
                .GreaterThan((short)0)
                .WithMessage("LocationId must be greater than zero.");

            RuleFor(x => x.QuantityDelta)
                .NotEqual((short)0)
                .WithMessage("QuantityDelta cannot be zero.");
        }
    }
}

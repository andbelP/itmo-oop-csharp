using Lab3.Calculations.MarketData;
using Lab3.Models.Items;
using System.Collections.Immutable;

namespace Lab3.Calculations.Nodes;

public sealed class PurchaseNode : IProductionNode
{
    private readonly ItemStack _purchase;
    private readonly IMarketPriceSource _priceSource;

    public PurchaseNode(ItemStack purchase, IMarketPriceSource priceSource)
    {
        ArgumentNullException.ThrowIfNull(purchase);
        ArgumentNullException.ThrowIfNull(priceSource);

        _purchase = purchase;
        _priceSource = priceSource;
    }

    public CalculationResult Calculate()
    {
        decimal? price = _priceSource.FindPrice(_purchase.Item.Id);
        if (price is null)
        {
            return new CalculationResult.Failure($"No market price found for {_purchase.Item.Name} ({_purchase.Item.Id}).");
        }

        return new CalculationResult.Success(
            price.Value * _purchase.Quantity,
            WorkCost: 0m,
            DurationMinutes: 0m,
            Purchases: ImmutableArray.Create(_purchase));
    }
}

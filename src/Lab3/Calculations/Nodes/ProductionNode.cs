using Lab3.Calculations.MarketData;
using Lab3.Models.Activities;
using Lab3.Models.Facilities;
using Lab3.Models.Items;
using Lab3.Models.Plans;

namespace Lab3.Calculations.Nodes;

public sealed class ProductionNode : IProductionNode
{
    private readonly Plan _plan;
    private readonly Facility _facility;
    private readonly int _runs;
    private readonly IReadOnlyCollection<IProductionNode> _children;
    private readonly ICostIndexSource _costIndexSource;

    public ProductionNode(
        Plan plan,
        Facility facility,
        int runs,
        IReadOnlyCollection<IProductionNode> children,
        ICostIndexSource costIndexSource)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(facility);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(runs);
        ArgumentNullException.ThrowIfNull(children);
        ArgumentNullException.ThrowIfNull(costIndexSource);

        IReadOnlyCollection<IProductionNode> childrenCopy = children.ToList().AsReadOnly();
        if (childrenCopy.Any(child => child is null))
        {
            throw new ArgumentException("Production node children cannot contain null entries.", nameof(children));
        }

        _plan = plan;
        _facility = facility;
        _runs = runs;
        _children = childrenCopy;
        _costIndexSource = costIndexSource;
    }

    public CalculationResult Calculate()
    {
        IActivity activity = _plan.Activity;
        FacilityBonuses? bonuses = _facility.FindBonuses(activity.Kind);
        if (bonuses is null)
        {
            return new CalculationResult.Failure($"Facility {_facility.Name} does not support {activity.Kind}.");
        }

        decimal? costIndex = _costIndexSource.FindCostIndex(_facility.SolarSystemId, activity.Kind);
        if (costIndex is null)
        {
            return new CalculationResult.Failure(
                $"No cost index found for {activity.Kind} in solar system {_facility.SolarSystemId}.");
        }

        decimal ownWorkCost = activity.CalculateCost(_plan.BaseCost, _runs, costIndex.Value, bonuses.Cost);
        decimal ownDuration = activity.CalculateDuration(_plan.BaseDuration, _runs, bonuses.Time);
        decimal totalCost = ownWorkCost;
        decimal workCost = ownWorkCost;
        decimal longestChildDuration = 0m;
        var purchases = new List<ItemStack>();

        foreach (IProductionNode child in _children)
        {
            CalculationResult result = child.Calculate();
            if (result is not CalculationResult.Success childResult)
            {
                return result;
            }

            totalCost += childResult.TotalCost;
            workCost += childResult.WorkCost;
            longestChildDuration = Math.Max(longestChildDuration, childResult.DurationMinutes);
            purchases.AddRange(childResult.Purchases);
        }

        IReadOnlyCollection<ItemStack> combinedPurchases = purchases
            .GroupBy(purchase => purchase.Item.Id)
            .Select(group => new ItemStack(group.First().Item, group.Sum(purchase => purchase.Quantity)))
            .ToList().AsReadOnly();

        return new CalculationResult.Success(totalCost, workCost, ownDuration + longestChildDuration, combinedPurchases);
    }
}

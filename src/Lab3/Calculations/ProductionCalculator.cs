using Lab3.Calculations.MarketData;
using Lab3.Calculations.Nodes;
using Lab3.Models.Facilities;
using Lab3.Models.Items;
using Lab3.Models.Plans;

namespace Lab3.Calculations;

public sealed class ProductionCalculator : IProductionCalculator
{
    private readonly PlanCatalog _planCatalog;
    private readonly IMarketPriceSource _priceSource;
    private readonly ICostIndexSource _costIndexSource;

    public ProductionCalculator(
        PlanCatalog planCatalog,
        IMarketPriceSource priceSource,
        ICostIndexSource costIndexSource)
    {
        ArgumentNullException.ThrowIfNull(planCatalog);
        ArgumentNullException.ThrowIfNull(priceSource);
        ArgumentNullException.ThrowIfNull(costIndexSource);

        _planCatalog = planCatalog;
        _priceSource = priceSource;
        _costIndexSource = costIndexSource;
    }

    public CalculationResult Calculate(
        ItemStack target,
        IReadOnlyCollection<ProductionAssignment> productionAssignments)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(productionAssignments);

        var facilitiesByItemId = new Dictionary<int, Facility>();
        foreach (ProductionAssignment assignment in productionAssignments)
        {
            ArgumentNullException.ThrowIfNull(assignment);
            ArgumentNullException.ThrowIfNull(assignment.Item);
            ArgumentNullException.ThrowIfNull(assignment.Facility);

            if (!facilitiesByItemId.TryAdd(assignment.Item.Id, assignment.Facility))
            {
                return new CalculationResult.Failure(
                    $"Multiple production assignments for {assignment.Item.Name} ({assignment.Item.Id}).");
            }
        }

        var productionPath = new HashSet<int>();
        NodeBuildingResult result = BuildNode(target, facilitiesByItemId, productionPath);
        if (result is NodeBuildingResult.Success success)
        {
            return success.Node.Calculate();
        }

        var failure = (NodeBuildingResult.Failure)result;
        return new CalculationResult.Failure(failure.Reason);
    }

    private NodeBuildingResult BuildNode(
        ItemStack target,
        IReadOnlyDictionary<int, Facility> facilitiesByItemId,
        HashSet<int> productionPath)
    {
        Item item = target.Item;
        if (!facilitiesByItemId.TryGetValue(item.Id, out Facility? facility))
        {
            return new NodeBuildingResult.Success(new PurchaseNode(target, _priceSource));
        }

        Plan? plan = _planCatalog.FindByProductId(item.Id);
        if (plan is null)
        {
            return new NodeBuildingResult.Failure($"No production plan found for {item.Name} ({item.Id}).");
        }

        FacilityBonuses? bonuses = facility.FindBonuses(plan.Activity.Kind);
        if (bonuses is null)
        {
            return new NodeBuildingResult.Failure($"Facility {facility.Name} does not support {plan.Activity.Kind}.");
        }

        if (!productionPath.Add(item.Id))
        {
            return new NodeBuildingResult.Failure($"Cyclic production dependency for {item.Name} ({item.Id}).");
        }

        int runs = (int)Math.Ceiling((decimal)target.Quantity / plan.OutputPerRun);
        IReadOnlyList<ItemStack> materials = plan.Activity.CalculateMaterials(plan.Materials, runs, bonuses.Material);
        var children = new List<IProductionNode>(materials.Count);

        foreach (ItemStack material in materials)
        {
            NodeBuildingResult result = BuildNode(material, facilitiesByItemId, productionPath);
            if (result is not NodeBuildingResult.Success success)
            {
                return result;
            }

            children.Add(success.Node);
        }

        productionPath.Remove(item.Id);
        return new NodeBuildingResult.Success(new ProductionNode(plan, facility, runs, children, _costIndexSource));
    }

    private abstract record NodeBuildingResult
    {
        public sealed record Success(IProductionNode Node) : NodeBuildingResult;

        public sealed record Failure(string Reason) : NodeBuildingResult;
    }
}

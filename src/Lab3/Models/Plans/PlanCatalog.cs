namespace Lab3.Models.Plans;

public sealed class PlanCatalog
{
    private readonly Dictionary<int, Plan> _plansByProductId = new();

    public PlanCatalog(IEnumerable<Plan> plans)
    {
        ArgumentNullException.ThrowIfNull(plans);

        foreach (Plan plan in plans)
        {
            if (plan is null)
            {
                throw new ArgumentException("Catalog cannot contain null plans.", nameof(plans));
            }

            if (!_plansByProductId.TryAdd(plan.Product.Id, plan))
            {
                throw new ArgumentException(
                    $"Catalog already contains a plan for product {plan.Product.Id}.",
                    nameof(plans));
            }
        }
    }

    public Plan? FindByProductId(int productId)
    {
        return _plansByProductId.GetValueOrDefault(productId);
    }
}
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P1Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P2Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Calculations.Storages;

public class MaterialStorage
{
    private readonly Dictionary<MaterialP0, decimal> _storageP0 = new();
    private readonly Dictionary<MaterialP1, decimal> _storageP1 = new();
    private readonly Dictionary<MaterialP2, decimal> _storageP2 = new();

    public record MaterialStorageSnapshot(
        IReadOnlyCollection<MaterialP0Stack> MaterialsP0,
        IReadOnlyCollection<MaterialP1Stack> MaterialsP1,
        IReadOnlyCollection<MaterialP2Stack> MaterialsP2);

    public void AppendMaterial(MaterialP0 material, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(material);
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);

        if (quantity == 0)
        {
            return;
        }

        bool result = _storageP0.TryAdd(material,  quantity);
        if (!result)
        {
            _storageP0[material] += quantity;
        }
    }

    public void AppendMaterial(MaterialP1 material, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(material);
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);

        if (quantity == 0)
        {
            return;
        }

        bool result = _storageP1.TryAdd(material,  quantity);
        if (!result)
        {
            _storageP1[material] += quantity;
        }
    }

    public void AppendMaterial(MaterialP2 material, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(material);
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);

        if (quantity == 0)
        {
            return;
        }

        bool result = _storageP2.TryAdd(material,  quantity);
        if (!result)
        {
            _storageP2[material] += quantity;
        }
    }

    public bool DecreaseMaterial(MaterialP0 material, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(material);
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);

        if (quantity == 0)
        {
            return true;
        }

        if (quantity > _storageP0.GetValueOrDefault(material))
        {
            return false;
        }

        _storageP0[material] -= quantity;
        return true;
    }

    public bool DecreaseMaterial(MaterialP1 material, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(material);
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);

        if (quantity == 0)
        {
            return true;
        }

        if (quantity > _storageP1.GetValueOrDefault(material))
        {
            return false;
        }

        _storageP1[material] -= quantity;
        return true;
    }

    public bool DecreaseMaterial(MaterialP2 material, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(material);
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);

        if (quantity == 0)
        {
            return true;
        }

        if (quantity > _storageP2.GetValueOrDefault(material))
        {
            return false;
        }

        _storageP2[material] -= quantity;
        return true;
    }

    public decimal GetMaterialQuantity(MaterialP0 material)
    {
        ArgumentNullException.ThrowIfNull(material);
        return _storageP0.GetValueOrDefault(material);
    }

    public decimal GetMaterialQuantity(MaterialP1 material)
    {
        ArgumentNullException.ThrowIfNull(material);
        return _storageP1.GetValueOrDefault(material);
    }

    public decimal GetMaterialQuantity(MaterialP2 material)
    {
        ArgumentNullException.ThrowIfNull(material);
        return _storageP2.GetValueOrDefault(material);
    }

    public MaterialStorageSnapshot GetSnapshot()
    {
        var materialP0Stacks = _storageP0.Select(m => new MaterialP0Stack(m.Key, m.Value)).ToList();
        var materialP1Stacks = _storageP1.Select(m => new MaterialP1Stack(m.Key, m.Value)).ToList();
        var materialP2Stacks = _storageP2.Select(m => new MaterialP2Stack(m.Key, m.Value)).ToList();
        return new MaterialStorageSnapshot(materialP0Stacks, materialP1Stacks,  materialP2Stacks);
    }
}
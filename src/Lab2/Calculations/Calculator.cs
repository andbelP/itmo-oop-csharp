using Itmo.ObjectOrientedProgramming.Lab2.Calculations.Storages;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.AdvancedFactories;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.BaseFactories;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Extractors;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Colonies;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P1Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Calculations;

public class Calculator
{
    public CalculationResult Calculate(Colony colony, int hours)
    {
        ArgumentNullException.ThrowIfNull(colony);
        if (hours <= 0)
        {
            throw new ArgumentException("hours must be positive.", nameof(hours));
        }

        MaterialStorage storage = new();
        var extractors = colony.Buildings.OfType<Extractor>().ToList();
        var baseFactories = colony.Buildings.OfType<BaseFactory>().ToList();
        var advancedFactories = colony.Buildings.OfType<AdvancedFactory>().ToList();

        for (int i = 0; i < hours; i++)
        {
            foreach (Extractor extractor in extractors)
            {
                storage.AppendMaterial(extractor.Material, extractor.TotalExtractionPerHour);
            }

            foreach (BaseFactory baseFactory in baseFactories)
            {
                bool canProcess = baseFactory.Recipe.From.All(ingredient => storage.GetMaterialQuantity(ingredient.Material) >= ingredient.Quantity);

                if (canProcess)
                {
                    storage.AppendMaterial(baseFactory.Recipe.To.Material, baseFactory.Recipe.To.Quantity);
                    foreach (MaterialP0Stack materialStack in baseFactory.Recipe.From)
                    {
                        storage.DecreaseMaterial(materialStack.Material,  materialStack.Quantity);
                    }
                }
            }

            foreach (AdvancedFactory advancedFactory in advancedFactories)
            {
                bool canProcess = advancedFactory.Recipe.From.All(ingredient => storage.GetMaterialQuantity(ingredient.Material) >= ingredient.Quantity);
                if (canProcess)
                {
                    storage.AppendMaterial(advancedFactory.Recipe.To.Material, advancedFactory.Recipe.To.Quantity);
                    foreach (MaterialP1Stack materialStack in advancedFactory.Recipe.From)
                    {
                        storage.DecreaseMaterial(materialStack.Material,  materialStack.Quantity);
                    }
                }
            }
        }

        MaterialStorage.MaterialStorageSnapshot storageSnapshot = storage.GetSnapshot();
        return new CalculationResult.Success(hours, storageSnapshot.MaterialsP0, storageSnapshot.MaterialsP1, storageSnapshot.MaterialsP2);
    }
}
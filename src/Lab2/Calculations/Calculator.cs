using Itmo.ObjectOrientedProgramming.Lab2.Calculations.Storages;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings;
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
        List<Extractor> extractors = new();
        List<BaseFactory> baseFactories = new();
        List<AdvancedFactory> advancedFactories = new();
        foreach (Building building in colony.Buildings)
        {
            switch (building)
            {
                case Extractor ex:
                    extractors.Add(ex);
                    break;
                case BaseFactory bf:
                    baseFactories.Add(bf);
                    break;
                case AdvancedFactory adv:
                    advancedFactories.Add(adv);
                    break;
            }
        }

        for (int i = 0; i < hours; i++)
        {
            foreach (Extractor extractor in extractors)
            {
                storage.AppendMaterial(extractor.Material, extractor.TotalExtractionPerHour);
            }

            foreach (BaseFactory baseFactory in baseFactories)
            {
                bool canProcess = true;
                foreach (MaterialP0Stack matetialStack in baseFactory.Recipe.From)
                {
                    if (storage.GetMaterialQuantity(matetialStack.Material) < matetialStack.Quantity)
                    {
                        canProcess = false;
                    }
                }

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
                bool canProcess = true;
                foreach (MaterialP1Stack materialStack in advancedFactory.Recipe.From)
                {
                    if (storage.GetMaterialQuantity(materialStack.Material) < materialStack.Quantity)
                    {
                        canProcess = false;
                    }
                }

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
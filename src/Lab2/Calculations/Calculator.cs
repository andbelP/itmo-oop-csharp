using Itmo.ObjectOrientedProgramming.Lab2.Calculations.Storages;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.AdvancedFabrics;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.BaseFabrics;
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
        List<BaseFabric> baseFabrics = new();
        List<AdvancedFabric> advancedFabrics = new();
        foreach (Building building in colony.Buildings)
        {
            switch (building)
            {
                case Extractor ex:
                    extractors.Add(ex);
                    break;
                case BaseFabric bf:
                    baseFabrics.Add(bf);
                    break;
                case AdvancedFabric adv:
                    advancedFabrics.Add(adv);
                    break;
            }
        }

        for (int i = 0; i < hours; i++)
        {
            foreach (Extractor extractor in extractors)
            {
                storage.AppendMaterial(extractor.Material, extractor.TotalExtractionPerHour);
            }

            foreach (BaseFabric baseFabric in baseFabrics)
            {
                bool canProcess = true;
                foreach (MaterialP0Stack matetialStack in baseFabric.Recipe.From)
                {
                    if (storage.GetMaterialQuantity(matetialStack.Material) < matetialStack.Quantity)
                    {
                        canProcess = false;
                    }
                }

                if (canProcess)
                {
                    storage.AppendMaterial(baseFabric.Recipe.To.Material, baseFabric.Recipe.To.Quantity);
                    foreach (MaterialP0Stack materialStack in baseFabric.Recipe.From)
                    {
                        storage.DecreaseMaterial(materialStack.Material,  materialStack.Quantity);
                    }
                }
            }

            foreach (AdvancedFabric advancedFabric in advancedFabrics)
            {
                bool canProcess = true;
                foreach (MaterialP1Stack materialStack in advancedFabric.Recipe.From)
                {
                    if (storage.GetMaterialQuantity(materialStack.Material) < materialStack.Quantity)
                    {
                        canProcess = false;
                    }
                }

                if (canProcess)
                {
                    storage.AppendMaterial(advancedFabric.Recipe.To.Material, advancedFabric.Recipe.To.Quantity);
                    foreach (MaterialP1Stack materialStack in advancedFabric.Recipe.From)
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
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Extractors;

public record Extractor : Building, IPrototype<Extractor>
{
    public int CountOfWorkers { get; }

    public MaterialP0 Material { get; }

    public decimal TotalExtractionPerHour => CountOfWorkers * PlanetType.MaterialAbundance[Material];

    internal Extractor(decimal cpuUsage, decimal pgUsage, PlanetType planetType, int countOfWorkers, MaterialP0 material) : base(
        cpuUsage,
        pgUsage,
        planetType)
    {
        Material = material;
        CountOfWorkers = countOfWorkers;

        // Валидация
    }

    public override Extractor Copy()
    {
        return new Extractor(CpuUsage, PgUsage, PlanetType, CountOfWorkers, Material);
    }
}
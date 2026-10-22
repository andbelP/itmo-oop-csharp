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
        ArgumentNullException.ThrowIfNull(material);

        if (cpuUsage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cpuUsage), "cpuUsage must be greater than or equal to 0");
        }

        if (pgUsage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pgUsage), "pgUsage must be greater than or equal to 0");
        }

        if (countOfWorkers < 1 || countOfWorkers > 10)
        {
            throw new ArgumentException("countOfWorkers must be between 1 and 10", nameof(countOfWorkers));
        }

        if (!planetType.MaterialAbundance.ContainsKey(material))
        {
            throw new ArgumentException($"material {material} not found", nameof(material));
        }

        Material = material;
        CountOfWorkers = countOfWorkers;
    }

    public override Extractor Copy()
    {
        return new Extractor(CpuUsage, PgUsage, PlanetType, CountOfWorkers, Material);
    }
}
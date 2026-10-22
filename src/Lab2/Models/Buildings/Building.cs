using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings;

public abstract record Building : IPrototype<Building>
{
    public decimal CpuUsage { get; }

    public decimal PgUsage { get; }

    public PlanetType PlanetType { get; }

    public abstract Building Copy();

    protected Building(decimal cpuUsage, decimal pgUsage, PlanetType planetType)
    {
        if (cpuUsage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cpuUsage), "cpuUsage must be greater than or equal to 0.");
        }

        if (pgUsage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pgUsage), "pgUsage must be greater than or equal to 0.");
        }

        CpuUsage = cpuUsage;
        PgUsage = pgUsage;
        PlanetType = planetType ?? throw new ArgumentNullException(nameof(planetType));
    }
}
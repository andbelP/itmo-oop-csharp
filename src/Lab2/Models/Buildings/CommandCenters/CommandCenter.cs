using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.CommandCenters;

public record CommandCenter
    : IPrototype<CommandCenter>
{
    public int Level { get; }

    public decimal CpuPower { get; }

    public decimal PgPower { get; }

    public PlanetType PlanetType { get; }

    internal CommandCenter(int level, decimal cpuPower, decimal pgPower, PlanetType planetType)
    {
        if (level > 5 || level < 0)
        {
            throw new ArgumentException("level must be between 0 and 5", nameof(level));
        }

        if (cpuPower < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cpuPower), "cpuPower must be greater than or equal to 0");
        }

        if (pgPower < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pgPower), "pgPower must be greater than or equal to 0");
        }

        Level = level;
        CpuPower = cpuPower;
        PgPower = pgPower;
        PlanetType = planetType ?? throw new ArgumentNullException(nameof(planetType));
    }

    public CommandCenter Copy()
    {
        return new CommandCenter(Level,  CpuPower, PgPower, PlanetType);
    }
}
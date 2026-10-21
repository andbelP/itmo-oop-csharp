using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.CommandCenters;

public record CommandCenter(int Level, decimal CpuPower, decimal PgPower, PlanetType PlanetType)
    : IPrototype<CommandCenter>
{
    public CommandCenter Copy()
    {
        return new CommandCenter(Level,  CpuPower, PgPower, PlanetType);
    }
}
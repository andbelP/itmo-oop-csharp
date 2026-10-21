using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings;

public abstract record Building(decimal CpuUsage, decimal PgUsage, PlanetType PlanetType) : IPrototype<Building>
{
    public abstract Building Copy();
}
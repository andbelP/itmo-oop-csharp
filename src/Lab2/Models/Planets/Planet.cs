using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Planets;

public class Planet
{
    public string Name { get; }

    public PlanetType PlanetType { get; }

    public Planet(string name, PlanetType planetType)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        PlanetType = planetType ?? throw new ArgumentNullException(nameof(planetType));
    }
}
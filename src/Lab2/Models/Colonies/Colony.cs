using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.CommandCenters;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Colonies;

public record Colony(Planet Planet, CommandCenter CommandCenter, IReadOnlyList<Building> Buildings)
{
    public ColonyCopyResult Copy(Planet targetPlanet)
    {
        if (Planet.PlanetType != targetPlanet.PlanetType)
        {
            return new ColonyCopyResult.Failure("Planet types are different");
        }

        List<Building> buildingsCopy = new();
        foreach (Building building in Buildings)
        {
            buildingsCopy.Add(building.Copy());
        }

        return new ColonyCopyResult.Success(new Colony(targetPlanet,  CommandCenter.Copy(), buildingsCopy));
    }
}
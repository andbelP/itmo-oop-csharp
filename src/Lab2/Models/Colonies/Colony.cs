using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.CommandCenters;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Colonies;

public partial record Colony
{
    public Planet Planet { get; }

    public CommandCenter CommandCenter { get; }

    public decimal TotalCpuUsage => Buildings.Sum(m => m.CpuUsage);

    public decimal TotalPgUsage => Buildings.Sum(m => m.PgUsage);

    public IReadOnlyList<Building> Buildings { get; }

    private Colony(Planet colonyPlanet, CommandCenter commandCenter, IReadOnlyList<Building> buildings)
    {
        Planet = colonyPlanet;
        CommandCenter = commandCenter;
        Buildings = buildings.ToList().AsReadOnly();
    }

    public ColonyCopyResult Copy(Planet targetPlanet)
    {
        ArgumentNullException.ThrowIfNull(targetPlanet);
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
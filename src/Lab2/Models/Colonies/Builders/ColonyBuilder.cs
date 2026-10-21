using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.CommandCenters;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Colonies.Builders;

public class ColonyBuilder
{
    private readonly Planet _planet;
    private readonly CommandCenter _commandCenter;
    private readonly List<Building> _buildings = new();

    public ColonyBuilder(Planet planet, CommandCenter commandCenter)
    {
        _planet = planet;
        _commandCenter = commandCenter;
    }

    public ColonyBuilder AddBuilding(Building building)
    {
        _buildings.Add(building);
        return this;
    }

    public ColonyBuildResult Build()
    {
        if (_planet.PlanetType != _commandCenter.PlanetType)
        {
            return new ColonyBuildResult.Failure("command center's planet type is not equal to the planet's planet type");
        }

        decimal cpuSum = 0;
        decimal pgSum = 0;

        foreach (Building building in _buildings)
        {
            cpuSum += building.CpuUsage;
            pgSum += building.PgUsage;
            if (building.PlanetType != _planet.PlanetType)
            {
                return new ColonyBuildResult.Failure("Building's planet type is not equal to the planet's planet type");
            }
        }

        if (cpuSum > _commandCenter.CpuPower)
        {
            return new ColonyBuildResult.Failure("total cpu sum is greater than command center cpu power");
        }

        if (pgSum > _commandCenter.PgPower)
        {
            return new ColonyBuildResult.Failure("total pg sum is greater than command center power");
        }

        return new ColonyBuildResult.Success(new Colony(_planet, _commandCenter, _buildings));
    }
}
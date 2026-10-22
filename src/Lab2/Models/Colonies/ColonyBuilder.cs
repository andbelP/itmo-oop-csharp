using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.CommandCenters;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Colonies;

public partial record Colony
{
    public static IPlanetBuilder CreateBuilder => new ColonyBuilder();

    private class ColonyBuilder : IColonyBuilder, IPlanetBuilder, ICommandCenterBuilder
    {
        private readonly List<Building> _buildings = new();
        private Planet? _planet;
        private CommandCenter? _commandCenter;

        public ColonyBuilder()
        { }

        public IColonyBuilder WithCommandCenter(CommandCenter commandCenter)
        {
            _commandCenter = commandCenter;
            return this;
        }

        public ICommandCenterBuilder WithPlanet(Planet planet)
        {
            _planet = planet;
            return this;
        }

        public IColonyBuilder WithBuilding(Building building)
        {
            _buildings.Add(building);
            return this;
        }

        public ColonyBuildResult Build()
        {
            if (_planet?.PlanetType != _commandCenter?.PlanetType)
            {
                return new ColonyBuildResult.Failure("command center's planet type is not equal to the planet's planet type");
            }

            decimal cpuSum = 0;
            decimal pgSum = 0;

            foreach (Building building in _buildings)
            {
                cpuSum += building.CpuUsage;
                pgSum += building.PgUsage;
                if (building.PlanetType != _planet?.PlanetType)
                {
                    return new ColonyBuildResult.Failure("Building's planet type is not equal to the planet's planet type");
                }
            }

            if (cpuSum > _commandCenter?.CpuPower)
            {
                return new ColonyBuildResult.Failure("total cpu sum is greater than command center cpu power");
            }

            if (pgSum > _commandCenter?.PgPower)
            {
                return new ColonyBuildResult.Failure("total pg sum is greater than command center power");
            }

            return new ColonyBuildResult.Success(new Colony(_planet!, _commandCenter!, _buildings.ToList().AsReadOnly()));
        }
    }
}

public interface IPlanetBuilder
{
    ICommandCenterBuilder WithPlanet(Planet planet);
}

public interface ICommandCenterBuilder
{
    IColonyBuilder WithCommandCenter(CommandCenter commandCenter);
}

public interface IColonyBuilder
{
    IColonyBuilder WithBuilding(Building building);

    ColonyBuildResult Build();
}
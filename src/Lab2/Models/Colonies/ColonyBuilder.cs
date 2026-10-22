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
            ArgumentNullException.ThrowIfNull(commandCenter);
            _commandCenter = commandCenter;
            return this;
        }

        public ICommandCenterBuilder WithPlanet(Planet planet)
        {
            ArgumentNullException.ThrowIfNull(planet);
            _planet = planet;
            return this;
        }

        public IColonyBuilder WithBuilding(Building building)
        {
            ArgumentNullException.ThrowIfNull(building);
            _buildings.Add(building);
            return this;
        }

        public ColonyBuildResult Build()
        {
            Planet planet = _planet ?? throw new InvalidOperationException("Planet must be specified before building a colony.");
            CommandCenter commandCenter = _commandCenter ?? throw new InvalidOperationException("Command center must be specified before building a colony.");

            if (planet.PlanetType != commandCenter.PlanetType)
            {
                return new ColonyBuildResult.Failure("command center's planet type is not equal to the planet's planet type");
            }

            decimal cpuSum = 0;
            decimal pgSum = 0;

            foreach (Building building in _buildings)
            {
                cpuSum += building.CpuUsage;
                pgSum += building.PgUsage;
                if (building.PlanetType != planet.PlanetType)
                {
                    return new ColonyBuildResult.Failure("Building's planet type is not equal to the planet's planet type");
                }
            }

            if (cpuSum > commandCenter.CpuPower)
            {
                return new ColonyBuildResult.Failure("total cpu sum is greater than command center cpu power");
            }

            if (pgSum > commandCenter.PgPower)
            {
                return new ColonyBuildResult.Failure("total pg sum is greater than command center power");
            }

            return new ColonyBuildResult.Success(new Colony(planet, commandCenter, _buildings.ToList().AsReadOnly()));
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
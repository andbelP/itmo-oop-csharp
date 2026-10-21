using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

public record TemperatePlanetType : PlanetType
{
    public TemperatePlanetType() : base(
        "Temperate",
        new Dictionary<MaterialP0, decimal>
        {
            [new MaterialP0("Complex Organisms")] = 1000,
            [new MaterialP0("Autotrophs")] = 1500,
            [new MaterialP0("Microorganisms")] = 1500,
        })
    { }
}
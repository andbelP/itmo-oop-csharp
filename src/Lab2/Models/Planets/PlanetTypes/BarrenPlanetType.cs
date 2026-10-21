using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

public record BarrenPlanetType : PlanetType
{
    public BarrenPlanetType() : base(
        "Barren",
        new Dictionary<MaterialP0, decimal>
        {
            [new MaterialP0("Base Metals")] = 1500,
            [new MaterialP0("Noble Metals")] = 1500,
            [new MaterialP0("Microorganisms")] = 1000,
        })
    { }
}
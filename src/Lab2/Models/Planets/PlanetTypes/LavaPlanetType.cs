using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

public record LavaPlanetType : PlanetType
{
    public LavaPlanetType() : base(
        "Lava",
        new Dictionary<MaterialP0, decimal>
        {
            [new MaterialP0("Base Metals")] = 1000,
            [new MaterialP0("Heavy Metals")] = 1500,
            [new MaterialP0("Felsic Magma")] = 1500,
        })
    { }
}
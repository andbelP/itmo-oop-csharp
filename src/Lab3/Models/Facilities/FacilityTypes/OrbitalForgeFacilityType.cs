using Lab3.Models.Activities;

namespace Lab3.Models.Facilities.FacilityTypes;

public sealed class OrbitalForgeFacilityType : FacilityType
{
    public OrbitalForgeFacilityType()
        : base(
            "OrbitalForge",
            [
                new FacilityBonuses(ActivityKind.Manufacturing, 0.02m, 0.10m, 0.02m),
                new FacilityBonuses(ActivityKind.Reaction, 0m, 0.1m, 0m)
            ])
    { }
}
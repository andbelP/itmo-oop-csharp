using Lab3.Models.Activities;

namespace Lab3.Models.Facilities.FacilityTypes;

public sealed class RaitaruFacilityType : FacilityType
{
    public RaitaruFacilityType()
        : base(
            "Raitaru",
            [new FacilityBonuses(ActivityKind.Manufacturing, 0.01m, 0.15m, 0.03m)])
    { }
}
using Lab3.Models.Activities;

namespace Lab3.Models.Facilities.FacilityTypes;

public sealed class TataraFacilityType : FacilityType
{
    public TataraFacilityType()
        : base(
            "Tatara",
            [new FacilityBonuses(ActivityKind.Reaction, 0m, 0.25m, 0m)])
    { }
}
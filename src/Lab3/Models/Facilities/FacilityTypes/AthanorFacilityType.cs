using Lab3.Models.Activities;

namespace Lab3.Models.Facilities.FacilityTypes;

public sealed class AthanorFacilityType : FacilityType
{
    public AthanorFacilityType()
        : base(
            "Athanor",
            [new FacilityBonuses(ActivityKind.Reaction, 0m, 0m, 0m)])
    { }
}
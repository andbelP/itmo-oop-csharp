using Lab3.Models.Activities;

namespace Lab3.Models.Facilities.FacilityTypes;

public sealed class SotiyoFacilityType : FacilityType
{
    public SotiyoFacilityType()
        : base(
            "Sotiyo",
            [new FacilityBonuses(ActivityKind.Manufacturing, 0.01m, 0.30m, 0.05m)])
    { }
}
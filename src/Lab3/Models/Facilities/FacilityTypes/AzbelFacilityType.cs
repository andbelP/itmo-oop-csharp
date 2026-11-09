using Lab3.Models.Activities;

namespace Lab3.Models.Facilities.FacilityTypes;

public sealed class AzbelFacilityType : FacilityType
{
    public AzbelFacilityType()
        : base(
            "Azbel",
            [new FacilityBonuses(ActivityKind.Manufacturing, 0.01m, 0.20m, 0.04m)])
    { }
}
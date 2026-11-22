using Lab3.Models.Activities;

namespace Lab3.Models.Facilities.FacilityTypes;

public sealed class NpcStationFacilityType : FacilityType
{
    public NpcStationFacilityType()
        : base(
            "NPC Station",
            [new FacilityBonuses(ActivityKind.Manufacturing, 0m, 0m, 0m)])
    { }
}
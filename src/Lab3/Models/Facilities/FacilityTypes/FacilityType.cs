using Lab3.Models.Activities;

namespace Lab3.Models.Facilities.FacilityTypes;

public abstract class FacilityType
{
    private readonly Dictionary<ActivityKind, FacilityBonuses> _bonusesByActivity;

    protected FacilityType(string name, IEnumerable<FacilityBonuses> bonusesByActivity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(bonusesByActivity);

        Name = name;
        _bonusesByActivity = new Dictionary<ActivityKind, FacilityBonuses>();

        foreach (FacilityBonuses bonuses in bonusesByActivity)
        {
            if (bonuses is null)
            {
                throw new ArgumentException("Activity bonuses cannot contain null entries.", nameof(bonusesByActivity));
            }

            _bonusesByActivity.Add(bonuses.ActivityKind, bonuses);
        }
    }

    public string Name { get; }

    public FacilityBonuses? FindBonuses(ActivityKind activityKind)
    {
        return _bonusesByActivity.GetValueOrDefault(activityKind);
    }
}
using Itmo.ObjectOrientedProgramming.Lab4.Models.Victims;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Fleets;

public sealed record VictimFleet
{
    public IReadOnlyList<Victim> Victims { get; }

    public VictimFleet(IReadOnlyList<Victim> victims)
    {
        ArgumentNullException.ThrowIfNull(victims);

        var victimList = victims.ToList();
        if (victimList.Count == 0)
        {
            throw new ArgumentException("Fleet cannot be empty.", nameof(victims));
        }

        if (victimList.Any(victim => victim is null))
        {
            throw new ArgumentException("Fleet cannot contain a null victim.", nameof(victims));
        }

        if (victimList.Select(victim => victim.Name).Distinct(StringComparer.Ordinal).Count() != victimList.Count)
        {
            throw new ArgumentException("Victim names must be unique within a fleet.", nameof(victims));
        }

        Victims = victimList.AsReadOnly();
    }
}

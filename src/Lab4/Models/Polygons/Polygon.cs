using Itmo.ObjectOrientedProgramming.Lab4.Models.FleetCommunication;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Routes;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships.States;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Squadrons;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Strategies;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Victims.Behaviors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

public sealed class Polygon
{
    private readonly Dictionary<string, string> _disruptions = new(StringComparer.Ordinal);
    private readonly IFleetMediator _headquarters;
    private readonly Dictionary<string, IVictimBehavior> _victimBehaviors;
    private readonly HashSet<TickSubscription> _subscriptions = [];

    public Polygon(PirateFleet pirates, VictimFleet victims, IFleetMediator? headquarters = null)
    {
        ArgumentNullException.ThrowIfNull(pirates);
        ArgumentNullException.ThrowIfNull(victims);

        _headquarters = headquarters ?? new Headquarters(new HighestPriceFirstStrategy(), []);
        _victimBehaviors = victims.Victims.ToDictionary(victim => victim.Name, victim => victim.Behavior, StringComparer.Ordinal);
        Pirates = pirates;

        Routes = Array.AsReadOnly(
            [
                new Route(RallyPoint, AsteroidBelt, 12),
                new Route(AsteroidBelt, Station, 8),
            ]);

        PirateShips = pirates.Squadrons
            .SelectMany(squadron => squadron.Pilots)
            .Select(pilot => new ShipInOperation(
                pilot.Callsign,
                new ShipCore(pilot.Ship, RallyPoint, new OnPositionShipState())))
            .ToList()
            .AsReadOnly();

        VictimShips = victims.Victims
            .Select(victim => new ShipInOperation(
                victim.Name,
                new ShipCore(victim.Ship, AsteroidBelt, new OnPositionShipState(), victim.Ship.MaxHealth, Station)))
            .ToList()
            .AsReadOnly();
    }

    public Point RallyPoint { get; } = new("Точка сбора");

    public Point AsteroidBelt { get; } = new("Астероидный пояс");

    public Point Station { get; } = new("Станция");

    public IReadOnlyList<Route> Routes { get; }

    public PirateFleet Pirates { get; private set; }

    public IReadOnlyList<ShipInOperation> PirateShips { get; private set; }

    public IReadOnlyList<ShipInOperation> VictimShips { get; }

    public int CurrentTick { get; private set; } = 1;

    public ShipInOperation? CurrentTarget { get; private set; }

    public OperationResult? Result { get; private set; }

    public bool IsComplete => Result is not null;

    public IDisposable Subscribe(Action<TickEvent> receive)
    {
        ArgumentNullException.ThrowIfNull(receive);

        var subscription = new TickSubscription(this, receive);
        _subscriptions.Add(subscription);
        return subscription;
    }

    public bool TryStartPilotJump(string callsign, Point destination)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(callsign);
        ArgumentNullException.ThrowIfNull(destination);

        return !IsComplete && TryStartJump(FindPilotShip(callsign), destination);
    }

    public bool TryStartVictimJump(string victimName)
        => TryStartJump(FindVictimShip(victimName), Station);

    public bool TryDisruptVictimEngine(string victimName)
        => FindVictimShip(victimName)?.TryDisruptEngine() == true;

    public bool TryRestoreVictimEngine(string victimName)
    {
        if (FindVictimShip(victimName)?.TryRestoreEngine(CurrentTick) != true)
        {
            return false;
        }

        ClearDisruptionFor(victimName);
        return true;
    }

    public string? FindDisruptedVictim(string executor)
        => _disruptions.GetValueOrDefault(executor);

    public bool TryDamageVictim(string victimName, int damage)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);

        ShipInOperation? victim = FindVictimShip(victimName);
        return victim is not null && ApplyDamage(victim, damage);
    }

    public void ProcessTick()
    {
        if (IsComplete)
        {
            return;
        }

        UpdateMainTarget();
        AttackMainTarget();

        foreach (ShipInOperation ship in PirateShips.Concat(VictimShips))
        {
            if (ship.BeginJump(CurrentTick))
            {
                Publish(new TickEvent.JumpStarted(CurrentTick, ship.Name));
            }
        }

        ReactToPirates();

        foreach (ShipInOperation ship in PirateShips.Concat(VictimShips))
        {
            Point? destination = ship.Destination;
            if (destination is not null && ship.CompleteJump(CurrentTick))
            {
                Publish(new TickEvent.JumpCompleted(CurrentTick, ship.Name, destination, ship.HasEscaped));
            }
        }

        if (VictimShips.All(ship => !ship.IsInOperation))
        {
            Result = new OperationResult(CurrentTick, VictimShips);
            CurrentTarget = null;
            return;
        }

        CurrentTick++;
    }

    internal Snapshot CreateSnapshot() => new(
        CurrentTick,
        Pirates,
        CurrentTarget?.Name,
        Result,
        PirateShips.Concat(VictimShips).Select(ship => ship.CreateSnapshot()).ToList().AsReadOnly(),
        _disruptions.ToList().AsReadOnly());

    internal void RestoreSnapshot(Snapshot snapshot)
    {
        UpdatePirateFleet(snapshot.Pirates);
        foreach ((ShipInOperation ship, ShipCore.Snapshot state) in PirateShips.Concat(VictimShips).Zip(snapshot.Ships))
        {
            ship.RestoreSnapshot(state);
        }

        _disruptions.Clear();
        foreach ((string executor, string target) in snapshot.Disruptions)
        {
            _disruptions.Add(executor, target);
        }

        CurrentTick = snapshot.Tick;
        CurrentTarget = snapshot.TargetName is null ? null : FindVictimShip(snapshot.TargetName);
        Result = snapshot.Result;
    }

    internal bool IsCommander(string callsign) => Pirates.Commander.Callsign == callsign;

    internal bool IsSquadronLeader(string callsign)
        => Pirates.Squadrons.Any(squadron => squadron.Leader?.Callsign == callsign);

    internal Squadron? FindSquadron(string name)
        => Pirates.Squadrons.FirstOrDefault(squadron => squadron.Name == name);

    internal Squadron? FindPilotSquadron(string callsign)
        => Pirates.Squadrons.FirstOrDefault(squadron => squadron.Pilots.Any(pilot => pilot.Callsign == callsign));

    internal bool CanStartGroupJump(IReadOnlyList<Pilot> participants)
        => participants.All(pilot => FindPilotShip(pilot.Callsign)?.CanStartJump(CurrentTick) == true);

    internal bool HasJumpRoutes(IReadOnlyList<Pilot> participants, Point destination, string? routeOriginIfEmpty)
    {
        if (participants.Count == 0 && routeOriginIfEmpty is not null)
        {
            return FindJumpRoute(FindPilotShip(routeOriginIfEmpty), destination) is not null;
        }

        return participants.All(pilot => FindJumpRoute(FindPilotShip(pilot.Callsign), destination) is not null);
    }

    internal void StartGroupJump(IReadOnlyList<Pilot> participants, Point destination)
    {
        foreach (Pilot pilot in participants)
        {
            TryStartJump(FindPilotShip(pilot.Callsign), destination);
        }
    }

    internal string? FindDisruptor(string victimName)
    {
        foreach ((string executor, string target) in _disruptions)
        {
            if (target == victimName)
            {
                return executor;
            }
        }

        return null;
    }

    internal bool TryDisruptEngine(string executor, string victimName)
    {
        string? previousVictim = FindDisruptedVictim(executor);
        if (previousVictim == victimName)
        {
            Publish(new TickEvent.EngineDisrupted(CurrentTick, victimName, executor, false));
            return true;
        }

        bool interruptedAcceleration = FindVictimShip(victimName)?.Destination is not null;
        if (!TryDisruptVictimEngine(victimName))
        {
            return false;
        }

        if (previousVictim is not null)
        {
            FindVictimShip(previousVictim)?.TryRestoreEngine(CurrentTick);
        }

        _disruptions[executor] = victimName;

        if (previousVictim is not null)
        {
            _headquarters.Notify(new FleetMessage.TargetLost(executor, previousVictim));
        }

        _headquarters.Notify(new FleetMessage.TargetCaught(executor, victimName));
        Publish(new TickEvent.EngineDisrupted(CurrentTick, victimName, executor, interruptedAcceleration));
        return true;
    }

    internal void ReleaseDisruption(string executor)
    {
        string? victimName = FindDisruptedVictim(executor);
        if (victimName is not null && TryRestoreVictimEngine(victimName))
        {
            Publish(new TickEvent.DisruptionReleased(CurrentTick, executor));
        }
    }

    internal Action AssignSquadron(string pilotCallsign, string squadronName)
    {
        Squadron source = Pirates.Squadrons.First(squadron =>
            squadron.Pilots.Any(pilot => pilot.Callsign == pilotCallsign));
        Pilot pilot = source.Pilots.First(candidate => candidate.Callsign == pilotCallsign);
        int originalPosition = source.Pilots.ToList().IndexOf(pilot);
        bool wasLeader = source.Leader == pilot;

        MovePilot(pilot, squadronName);
        return () => MovePilot(pilot, source.Name, originalPosition, wasLeader);
    }

    internal Action AssignSquadronLeader(string squadronName, string pilotCallsign)
    {
        Squadron squadron = Pirates.Squadrons.First(candidate => candidate.Name == squadronName);
        Pilot leader = squadron.Pilots.First(pilot => pilot.Callsign == pilotCallsign);

        SetSquadronLeader(squadronName, leader);
        return () => SetSquadronLeader(squadronName, squadron.Leader);
    }

    internal ShipInOperation? FindPilotShip(string callsign)
        => PirateShips.FirstOrDefault(pirate => pirate.Name == callsign);

    internal ShipInOperation? FindVictimShip(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return VictimShips.FirstOrDefault(victim => victim.Name == name);
    }

    internal void Publish(TickEvent tickEvent)
    {
        foreach (TickSubscription subscription in _subscriptions.ToArray())
        {
            if (_subscriptions.Contains(subscription))
            {
                subscription.Receive(tickEvent);
            }
        }
    }

    private void MovePilot(Pilot pilot, string squadronName, int? position = null, bool restoreLeadership = false)
    {
        Squadron source = Pirates.Squadrons.First(squadron => squadron.Pilots.Contains(pilot));
        if (source.Name != squadronName)
        {
            Squadron destination = Pirates.Squadrons.First(squadron => squadron.Name == squadronName);
            var updatedSource = new Squadron(
                source.Name,
                source.Pilots.Where(candidate => candidate != pilot).ToArray(),
                source.Leader == pilot ? null : source.Leader);

            var destinationPilots = destination.Pilots.ToList();
            destinationPilots.Insert(position ?? destinationPilots.Count, pilot);
            var updatedDestination = new Squadron(
                destination.Name,
                destinationPilots,
                restoreLeadership ? pilot : destination.Leader);

            UpdatePirateFleet(new PirateFleet(
                Pirates.Squadrons.Select(squadron => squadron.Name == source.Name ? updatedSource : squadron)
                    .Select(squadron => squadron.Name == destination.Name ? updatedDestination : squadron)
                    .ToArray(),
                Pirates.Commander));
        }

        Publish(new TickEvent.SquadronAssigned(CurrentTick, pilot.Callsign, squadronName, source.Name));
    }

    private void SetSquadronLeader(string squadronName, Pilot? leader)
    {
        Squadron squadron = Pirates.Squadrons.First(candidate => candidate.Name == squadronName);
        var updated = new Squadron(squadron.Name, squadron.Pilots, leader);
        Squadron[] squadrons = Pirates.Squadrons
            .Select(candidate => candidate.Name == squadronName ? updated : candidate)
            .ToArray();
        Pirates = new PirateFleet(squadrons, Pirates.Commander);

        if (leader is not null)
        {
            Publish(new TickEvent.SquadronLeaderAssigned(CurrentTick, leader.Callsign, squadronName));
        }
        else if (squadron.Leader is not null)
        {
            Publish(new TickEvent.SquadronLeaderRemoved(CurrentTick, squadron.Leader.Callsign, squadronName));
        }
    }

    private void UpdatePirateFleet(PirateFleet pirates)
    {
        var shipsByCallsign = PirateShips.ToDictionary(ship => ship.Name, StringComparer.Ordinal);
        Pirates = pirates;
        PirateShips = pirates.Squadrons.SelectMany(squadron => squadron.Pilots)
            .Select(pilot => shipsByCallsign[pilot.Callsign])
            .ToList()
            .AsReadOnly();
    }

    private void ClearDisruptionFor(string victimName)
    {
        string? executor = FindDisruptor(victimName);
        if (executor is not null)
        {
            _disruptions.Remove(executor);
            _headquarters.Notify(new FleetMessage.TargetLost(executor, victimName));
        }
    }

    private void UpdateMainTarget()
    {
        ShipInOperation? currentTarget = CurrentTarget;
        if (currentTarget is not null && IsTargetAvailable(currentTarget))
        {
            return;
        }

        CurrentTarget = null;
        if (!PirateShips.Any(ship => ship.Location == AsteroidBelt))
        {
            return;
        }

        ShipInOperation[] candidates = VictimShips.Where(IsTargetAvailable).ToArray();
        ShipInOperation? target = _headquarters.SelectTarget(candidates);
        CurrentTarget = target;
        if (target is not null)
        {
            Publish(new TickEvent.MainTargetAssigned(CurrentTick, target.Name));
        }
    }

    private void AttackMainTarget()
    {
        ShipInOperation? target = CurrentTarget;
        if (target is null)
        {
            return;
        }

        long damage = PirateShips
            .Where(pirate => pirate.Location == target.Location && !_disruptions.ContainsKey(pirate.Name))
            .Sum(pirate => (long)((PirateShip)pirate.Ship).DamagePerTick);

        if (damage > 0)
        {
            ApplyDamage(target, damage);
        }
    }

    private bool ApplyDamage(ShipInOperation victim, long damage)
    {
        // A victim's health fits in an int even if the fleet's combined damage does not.
        if (!victim.TryTakeDamage((int)Math.Min(int.MaxValue, damage)))
        {
            return false;
        }

        int remainingHealth = victim.RemainingHealth.GetValueOrDefault();
        Publish(new TickEvent.DamageReceived(CurrentTick, victim.Name, remainingHealth, damage));
        if (!victim.IsInOperation)
        {
            ClearDisruptionFor(victim.Name);
            Publish(new TickEvent.ShipDestroyed(CurrentTick, victim.Name));
        }

        return true;
    }

    private void ReactToPirates()
    {
        if (!PirateShips.Any(pirate => pirate.Location == AsteroidBelt))
        {
            return;
        }

        foreach (ShipInOperation victim in VictimShips.Where(IsTargetAvailable))
        {
            _victimBehaviors[victim.Name].React(this, victim);
        }
    }

    private bool IsTargetAvailable(ShipInOperation victim)
        => victim.IsInOperation && victim.Location == AsteroidBelt;

    private bool TryStartJump(ShipInOperation? ship, Point destination)
    {
        Route? route = FindJumpRoute(ship, destination);
        if (ship is null || route is null || !ship.TryStartJump(destination, route.Distance, CurrentTick))
        {
            return false;
        }

        Publish(new TickEvent.AccelerationStarted(CurrentTick, ship.Name));
        return true;
    }

    private Route? FindJumpRoute(ShipInOperation? ship, Point destination)
    {
        Point? location = ship?.Location;
        if (location is null)
        {
            return null;
        }

        return Routes.FirstOrDefault(candidate =>
            (candidate.FirstPoint == location && candidate.SecondPoint == destination)
            || (candidate.SecondPoint == location && candidate.FirstPoint == destination));
    }

    private void RemoveSubscription(TickSubscription subscription)
        => _subscriptions.Remove(subscription);

    internal sealed record Snapshot(
        int Tick,
        PirateFleet Pirates,
        string? TargetName,
        OperationResult? Result,
        IReadOnlyList<ShipCore.Snapshot> Ships,
        IReadOnlyList<KeyValuePair<string, string>> Disruptions);

    private sealed class TickSubscription(Polygon polygon, Action<TickEvent> receive) : IDisposable
    {
        public Action<TickEvent> Receive { get; } = receive;

        public void Dispose() => polygon.RemoveSubscription(this);
    }
}

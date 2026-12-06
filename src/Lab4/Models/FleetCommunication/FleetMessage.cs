namespace Itmo.ObjectOrientedProgramming.Lab4.Models.FleetCommunication;

public abstract record FleetMessage
{
    private FleetMessage() { }

    public sealed record TargetCaught(string Interceptor, string VictimName) : FleetMessage;

    public sealed record TargetLost(string Interceptor, string VictimName) : FleetMessage;

    public sealed record MainTargetAssigned(string VictimName) : FleetMessage;
}

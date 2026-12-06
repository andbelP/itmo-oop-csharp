namespace Itmo.ObjectOrientedProgramming.Lab4.Models.FleetCommunication;

public interface IFleetMessageReceiver
{
    void Receive(FleetMessage message);
}

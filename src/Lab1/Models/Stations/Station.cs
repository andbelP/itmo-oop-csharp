namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Stations;

public record Station : IStation
{
    public decimal Fee { get; }

    public Station(decimal fee)
    {
        if (fee < 0m || fee > 1m)
        {
            throw new ArgumentException("Fee must be between 0m and 1m", nameof(fee));
        }

        Fee = fee;
    }
}
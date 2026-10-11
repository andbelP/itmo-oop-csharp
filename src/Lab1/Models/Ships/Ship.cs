namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;

public abstract record Ship
{
    public string Name { get; }

    public decimal HoldVolume { get; }

    public decimal Speed { get; }

    public decimal BookingCost { get; }

    protected Ship(string name, decimal holdVolume, decimal speed, decimal bookingCost)
    {
        if (name is null)
        {
            throw new ArgumentException("Ship name cannot be null", nameof(name));
        }

        if (holdVolume <= 0)
        {
            throw new ArgumentException("Ship hold volume cannot be <= 0", nameof(holdVolume));
        }

        if (speed <= 0)
        {
            throw new ArgumentException("Ship speed cannot be <= 0", nameof(speed));
        }

        if (bookingCost <= 0)
        {
            throw new ArgumentException("Ship booking cost cannot be <= 0", nameof(bookingCost));
        }

        Name = name;
        HoldVolume = holdVolume;
        Speed = speed;
        BookingCost = bookingCost;
    }

    public abstract decimal? GetExtractionPerCycle(int cycleNumber);
}
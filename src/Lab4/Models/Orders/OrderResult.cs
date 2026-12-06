namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders;

public abstract record OrderResult
{
    private OrderResult() { }

    public sealed record Accepted : OrderResult
    {
        public Accepted()
            : this([])
        {
        }

        public Accepted(Action undo)
            : this()
        {
            ArgumentNullException.ThrowIfNull(undo);

            Undo = undo;
        }

        internal Accepted(IEnumerable<string> skippedPilots)
        {
            SkippedPilots = skippedPilots.ToList().AsReadOnly();
        }

        public IReadOnlyList<string> SkippedPilots { get; }

        internal Action? Undo { get; }
    }

    public sealed record Rejected(string Reason) : OrderResult;
}

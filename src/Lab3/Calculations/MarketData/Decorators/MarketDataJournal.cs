namespace Lab3.Calculations.MarketData.Decorators;

public sealed class MarketDataJournal
{
    private readonly List<string> _entries = new();

    public IReadOnlyList<string> GetEntries()
    {
        return _entries.ToArray();
    }

    public void AddEntry(string entry)
    {
        _entries.Add(entry);
    }
}

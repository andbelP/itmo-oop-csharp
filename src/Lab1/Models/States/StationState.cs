using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Stations;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.States;

public class StationState
{
    private const int OrePortionSize = 100;

    public IStation Station { get; init; }

    public int RemainingUnits { get; private set; }

    private readonly Dictionary<Mineral, int> _minerals = new();

    public IReadOnlyList<MineralStack> MinedMinerals =>
        _minerals.Where(p => p.Value > 0).Select(p => new MineralStack(p.Key, p.Value)).ToList();

    public StationState(IStation station)
    {
        Station = station;
    }

    public void ProcessOre(Ore ore, decimal volume)
    {
        int units = (int)(volume / ore.UnitVolume);
        RemainingUnits += units;

        int portions = RemainingUnits / OrePortionSize;
        RemainingUnits %= OrePortionSize;

        foreach (MineralStack mineralStack in ore.Outputs)
        {
            int quantityToAdd = mineralStack.Quantity * portions;
            if (_minerals.ContainsKey(mineralStack.Mineral))
            {
                _minerals[mineralStack.Mineral] += quantityToAdd;
            }
            else
            {
                _minerals[mineralStack.Mineral] = quantityToAdd;
            }
        }
    }
}
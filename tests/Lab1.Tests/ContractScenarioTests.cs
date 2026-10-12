using Itmo.ObjectOrientedProgramming.Lab1.Models.AsteroidBelts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;
using Itmo.ObjectOrientedProgramming.Lab1.Models.PriceList;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Stations;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Strategy;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

// Тестовые сценарии из задания (раздел «Тестовые сценарии»).
// Значения по умолчанию: флот – один Venture, стратегия «Общий трюм»;
// пояс «Пояс A» – 4 а.е., Veldspar; налог 0;
// прайс-лист – Tritanium 4, Pyerite 10, Mexallon 70, Isogen 150.
public class ContractScenarioTests
{
    private readonly MineralPriceList _mineralPriceList;

    public ContractScenarioTests()
    {
        _mineralPriceList = new MineralPriceList()
            .Add(new Tritanium(), 4.0m)
            .Add(new Pyerite(), 10.0m)
            .Add(new Mexallon(), 70.0m)
            .Add(new Isogen(), 150.0m);
    }

    [Fact(DisplayName = "Сценарий 1. Контракт на срок")]
    public void TimeContract_WithSingleVenture_IsCompleted()
    {
        var calculator = new Calculator();

        // Arrange: контракт на 6 ч
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс А", 4m, new Veldspar());

        var contract = new TimeContract(belt, fleet, _mineralPriceList, 6);
        var station = new Station(0);
        ContractResult rawResult = calculator.Calculate(contract, station);

        ContractResult.Completed result = Assert.IsType<ContractResult.Completed>(rawResult);
        Assert.Equal(1, result.FlightCount);
        Assert.Equal(6m, result.SpentTime);
        Assert.Equal(400m, result.ExtractedVolume);

        Assert.Equal(32000m, result.Revenue);
        Assert.Equal(6000m, result.RentPrice);
        Assert.Equal(26000m, result.Profit);

        Assert.Single(result.EarnedMinerals, p => p.Mineral is Tritanium);
    }

    [Fact(DisplayName = "Сценарий 2. Пустой флот")]
    public void Fleet_WithoutShips_CannotBeCreated()
    {
        Assert.Throws<ArgumentException>(() => new Fleet(Array.Empty<Ship>(), new SharedHoldStrategy()));
    }

    [Fact(DisplayName = "Сценарий 3. Контракт на объём")]
    public void VolumeContract_WithSingleVenture_IsCompleted()
    {
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс A", 4m, new Veldspar());
        var contract = new VolumeContract(belt, fleet, _mineralPriceList, 1000m);
        var station = new Station(0m);

        ContractResult result = calculator.Calculate(contract, station);

        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.Equal(3, completed.FlightCount);
        Assert.Equal(16m, completed.SpentTime);
        Assert.Equal(1000m, completed.ExtractedVolume);
        Assert.Equal(80000m, completed.Revenue);
        Assert.Equal(16000m, completed.RentPrice);
        Assert.Equal(64000m, completed.Profit);

        MineralStack tritaniumStack = Assert.Single(completed.EarnedMinerals, m => m.Mineral is Tritanium);
        Assert.Equal(20000, tritaniumStack.Quantity);

        // Assert: выполнен; 3 рейса (400, 400, 200 м³), время работы 16 ч;
        // Tritanium – 20 000; выручка 80 000, аренда 16 000, прибыль 64 000
    }

    [Fact(DisplayName = "Сценарий 4. Отклонение по сроку")]
    public void TimeContract_TooShort_IsRejected()
    {
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс A", 4m, new Veldspar());
        var contract = new TimeContract(belt, fleet, _mineralPriceList, 2);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert: отклонён – срока не хватает на один рейс
        ContractResult.Rejected rejected = Assert.IsType<ContractResult.Rejected>(result);
        Assert.False(string.IsNullOrWhiteSpace(rejected.Reason));
    }

    [Fact(DisplayName = "Сценарий 5. Отклонение по прайс-листу")]
    public void Contract_WithIncompletePriceList_IsRejected()
    {
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс A", 4m, new Scordite());

        MineralPriceList incompletePriceList = new MineralPriceList()
            .Add(new Tritanium(), 4.0m)
            .Add(new Mexallon(), 70.0m)
            .Add(new Isogen(), 150.0m);

        var contract = new TimeContract(belt, fleet, incompletePriceList, 6);
        var station = new Station(0m);

        ContractResult result = calculator.Calculate(contract, station);

        ContractResult.Rejected rejected = Assert.IsType<ContractResult.Rejected>(result);
        Assert.False(string.IsNullOrWhiteSpace(rejected.Reason));
    }
}

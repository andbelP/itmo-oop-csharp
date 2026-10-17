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
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс А", 4m, new Veldspar());
        var contract = new TimeContract(belt, fleet, _mineralPriceList, 6);
        var station = new Station(0);

        // Act
        ContractResult rawResult = calculator.Calculate(contract, station);

        // Assert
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
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Fleet(Array.Empty<Ship>(), new SharedHoldStrategy()));
    }

    [Fact(DisplayName = "Сценарий 3. Контракт на объём")]
    public void VolumeContract_WithSingleVenture_IsCompleted()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс A", 4m, new Veldspar());
        var contract = new VolumeContract(belt, fleet, _mineralPriceList, 1000m);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.Equal(3, completed.FlightCount);
        Assert.Equal(16m, completed.SpentTime);
        Assert.Equal(1000m, completed.ExtractedVolume);
        Assert.Equal(80000m, completed.Revenue);
        Assert.Equal(16000m, completed.RentPrice);
        Assert.Equal(64000m, completed.Profit);

        MineralStack tritaniumStack = Assert.Single(completed.EarnedMinerals, m => m.Mineral is Tritanium);
        Assert.Equal(20000, tritaniumStack.Quantity);
    }

    [Fact(DisplayName = "Сценарий 4. Отклонение по сроку")]
    public void TimeContract_TooShort_IsRejected()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс A", 4m, new Veldspar());
        var contract = new TimeContract(belt, fleet, _mineralPriceList, 2);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Rejected rejected = Assert.IsType<ContractResult.Rejected>(result);
        Assert.False(string.IsNullOrWhiteSpace(rejected.Reason));
    }

    [Fact(DisplayName = "Сценарий 5. Отклонение по прайс-листу")]
    public void Contract_WithIncompletePriceList_IsRejected()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс A", 4m, new Scordite());

        MineralPriceList incompletePriceList = new MineralPriceList()
            .Add(new Tritanium(), 4.0m)
            .Add(new Mexallon(), 70.0m)
            .Add(new Isogen(), 150.0m);

        var contract = new TimeContract(belt, fleet, incompletePriceList, 6);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Rejected rejected = Assert.IsType<ContractResult.Rejected>(result);
        Assert.False(string.IsNullOrWhiteSpace(rejected.Reason));
    }

    [Fact(DisplayName = "Сценарий 6: во флоте только перевозчики")]
    public void Contract_WithCarrierOnlyFleet_IsRejected()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Epithal() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс A", 4m, new Veldspar());
        var contract = new TimeContract(belt, fleet, _mineralPriceList, 10m);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Rejected rejected = Assert.IsType<ContractResult.Rejected>(result);
        Assert.False(string.IsNullOrWhiteSpace(rejected.Reason));
    }

    [Fact(DisplayName = "Сценарий 7: Общий трюм, Venture добывает в трюм Epithal")]
    public void SharedHoldStrategy_VentureFillsEpithalHold()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture(), new Epithal() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс Б", 2m, new Veldspar());
        var contract = new TimeContract(belt, fleet, _mineralPriceList, 9m);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.Equal(1, completed.FlightCount);
        Assert.Equal(9m, completed.SpentTime);
        Assert.Equal(700m, completed.ExtractedVolume);
        MineralStack tritanium = Assert.Single(completed.EarnedMinerals, m => m.Mineral is Tritanium);
        Assert.Equal(14000, tritanium.Quantity);
        Assert.Equal(0, completed.RemainingOreUnits);
    }

    [Fact(DisplayName = "Сценарий 8: раздельный трюм")]
    public void SeparatedHoldStrategy_MiningStopsWhenOwnHoldIsFull()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture(), new Epithal() }, new SeparatedHoldStrategy());
        AsteroidBelt belt = new("Пояс Б", 2m, new Veldspar());
        var contract = new TimeContract(belt, fleet, _mineralPriceList, 8m);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.Equal(1, completed.FlightCount);
        Assert.Equal(6m, completed.SpentTime);
        Assert.Equal(400m, completed.ExtractedVolume);
        MineralStack tritanium = Assert.Single(completed.EarnedMinerals, m => m.Mineral is Tritanium);
        Assert.Equal(8000, tritanium.Quantity);
    }

    [Fact(DisplayName = "Сценарий 9: Проверка Prospect(75 в первом, 150 в последующих)")]
    public void Prospect_Mines75InFirstCycleAnd150InSubsequentCycles()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Prospect() }, new SeparatedHoldStrategy());
        AsteroidBelt belt = new("Пояс С", 5m, new Veldspar());
        var contract = new TimeContract(belt, fleet, _mineralPriceList, 4m);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.Equal(4m, completed.SpentTime);
        Assert.Equal(225m, completed.ExtractedVolume);
    }

    [Fact(DisplayName = "Сценарий 10: Pyroxeres с дробной частью и остатком на станции")]
    public void OreProcessing_PyroxeresWithFractionalUnitsAndRemainingStoreUnits()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пироксерес Пояс", 4m, new Pyroxeres());
        var contract = new VolumeContract(belt, fleet, _mineralPriceList, 100m);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.Equal(100m, completed.ExtractedVolume);
        Assert.Equal(33, completed.RemainingOreUnits);

        MineralStack pyerite = Assert.Single(completed.EarnedMinerals, m => m.Mineral is Pyerite);
        Assert.Equal(135, pyerite.Quantity);

        MineralStack mexallon = Assert.Single(completed.EarnedMinerals, m => m.Mineral is Mexallon);
        Assert.Equal(45, mexallon.Quantity);
    }

    [Fact(DisplayName = "Сценарий 11: остаток с первого рейса накапливается во второ1")]
    public void OreProcessing_AccumulatesRemainingUnitsAcrossFlights()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пироксерес Пояс", 4m, new Pyroxeres());
        var contract = new VolumeContract(belt, fleet, _mineralPriceList, 500m);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.Equal(2, completed.FlightCount);
        Assert.Equal(500m, completed.ExtractedVolume);
        Assert.Equal(66, completed.RemainingOreUnits);

        MineralStack pyerite = Assert.Single(completed.EarnedMinerals, m => m.Mineral is Pyerite);
        Assert.Equal(720, pyerite.Quantity);

        MineralStack mexallon = Assert.Single(completed.EarnedMinerals, m => m.Mineral is Mexallon);
        Assert.Equal(240, mexallon.Quantity);
    }

    [Fact(DisplayName = "Сценарий 12: станция с налогом")]
    public void StationFee_DeductsFromRevenueCorrectly()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс А", 4m, new Veldspar());
        var contract = new TimeContract(belt, fleet, _mineralPriceList, 6m);
        var station = new Station(0.10m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.Equal(32000m, completed.Revenue);
        Assert.Equal(6000m, completed.RentPrice);
        Assert.Equal(3200m, completed.Fee);
        Assert.Equal(22800m, completed.Profit);
    }

    [Fact(DisplayName = "Сценарий 13: Отрицательная прибыль, контракт принимается")]
    public void NegativeProfit_ContractIsStillCompleted()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Prospect() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Далекий пояс", 20m, new Veldspar());
        var contract = new VolumeContract(belt, fleet, _mineralPriceList, 75m);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.True(completed.Profit < 0m);
        Assert.Equal(5600m, completed.Revenue);
        Assert.Equal(13500m, completed.RentPrice);
        Assert.Equal(-7900m, completed.Profit);
    }

    [Fact(DisplayName = "Сценарий 14: проверка скорости флота (минимальная из скоростей кораблей)")]
    public void FleetSpeed_DeterminedBySlowestShip()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Prospect(), new Epithal() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс", 4m, new Veldspar());
        var contract = new VolumeContract(belt, fleet, _mineralPriceList, 75m);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.Equal(5m, completed.SpentTime);
        Assert.Equal(75m, completed.ExtractedVolume);
        Assert.Equal(10000m, completed.RentPrice);
    }

    [Fact(DisplayName = "Сценарий 15: корабли добывают вместе")]
    public void Fleet_VentureAndProspect_MineTogetherInSingleCycle()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture(), new Prospect() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс", 4m, new Veldspar());
        var contract = new VolumeContract(belt, fleet, _mineralPriceList, 175m);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.Equal(1, completed.FlightCount);
        Assert.Equal(3m, completed.SpentTime);
        Assert.Equal(175m, completed.ExtractedVolume);
        Assert.Equal(50, completed.RemainingOreUnits);
        Assert.Equal(13600m, completed.Revenue);
        Assert.Equal(7500m, completed.RentPrice);
        Assert.Equal(6100m, completed.Profit);
    }

    [Fact(DisplayName = "Сценарий 16: перевыполнение плана на обьем")]
    public void VolumeContract_OverfulfillsVolumeWhenCycleQuantized()
    {
        // Arrange
        var calculator = new Calculator();
        Fleet fleet = new(new List<Ship> { new Venture() }, new SharedHoldStrategy());
        AsteroidBelt belt = new("Пояс", 4m, new Veldspar());
        var contract = new VolumeContract(belt, fleet, _mineralPriceList, 150m);
        var station = new Station(0m);

        // Act
        ContractResult result = calculator.Calculate(contract, station);

        // Assert
        ContractResult.Completed completed = Assert.IsType<ContractResult.Completed>(result);
        Assert.Equal(200m, completed.ExtractedVolume);
        MineralStack tritanium = Assert.Single(completed.EarnedMinerals, m => m.Mineral is Tritanium);
        Assert.Equal(4000, tritanium.Quantity);
    }
}



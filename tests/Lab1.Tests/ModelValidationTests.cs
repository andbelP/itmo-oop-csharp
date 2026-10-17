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

public class ModelValidationTests
{
    [Fact(DisplayName = "Валидация Station")]
    public void Station_ThrowsArgumentException_WhenFeeIsInvalid()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Station(-0.01m));
        Assert.Throws<ArgumentException>(() => new Station(1.01m));
    }

    [Fact(DisplayName = "Валидация Fleet")]
    public void Fleet_ThrowsArgumentException_WhenArgumentsAreInvalid()
    {
        // Arrange
        var strategy = new SharedHoldStrategy();
        var ship = new Venture();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Fleet(null!, strategy));
        Assert.Throws<ArgumentException>(() => new Fleet(Array.Empty<Ship>(), strategy));
        Assert.Throws<ArgumentException>(() => new Fleet(new[] { ship }, null!));
    }

    [Fact(DisplayName = "Валидация AsteroidBelt")]
    public void AsteroidBelt_ThrowsArgumentException_WhenArgumentsAreInvalid()
    {
        // Arrange
        var ore = new Veldspar();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new AsteroidBelt(null!, 5m, ore));
        Assert.Throws<ArgumentException>(() => new AsteroidBelt("Пояс A", 0m, ore));
        Assert.Throws<ArgumentException>(() => new AsteroidBelt("Пояс A", -5m, ore));
        Assert.Throws<ArgumentException>(() => new AsteroidBelt("Пояс A", 5m, null!));
    }

    [Fact(DisplayName = "Валидация TimeContract")]
    public void TimeContract_ThrowsArgumentOutOfRangeException_WhenDurationIsNotPositive()
    {
        // Arrange
        var fleet = new Fleet(new[] { new Venture() }, new SharedHoldStrategy());
        var belt = new AsteroidBelt("Пояс A", 4m, new Veldspar());
        MineralPriceList priceList = new MineralPriceList().Add(new Tritanium(), 4m);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new TimeContract(belt, fleet, priceList, 0m));
        Assert.Throws<ArgumentException>(() => new TimeContract(belt, fleet, priceList, -5m));
    }

    [Fact(DisplayName = "Валидация VolumeContract")]
    public void VolumeContract_ThrowsArgumentException_WhenVolumeIsNotPositive()
    {
        // Arrange
        var fleet = new Fleet(new[] { new Venture() }, new SharedHoldStrategy());
        var belt = new AsteroidBelt("Пояс A", 4m, new Veldspar());
        MineralPriceList priceList = new MineralPriceList().Add(new Tritanium(), 4m);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new VolumeContract(belt, fleet, priceList, 0m));
        Assert.Throws<ArgumentException>(() => new VolumeContract(belt, fleet, priceList, -100m));
    }

    [Fact(DisplayName = "Валидация MineralStack")]
    public void MineralStack_ThrowsException_WhenArgumentsAreInvalid()
    {
        // Arrange
        var mineral = new Tritanium();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new MineralStack(null!, 100));
        Assert.Throws<ArgumentException>(() => new MineralStack(mineral, 0));
        Assert.Throws<ArgumentException>(() => new MineralStack(mineral, -10));
    }

    [Fact(DisplayName = "Валидация MineralPriceList")]
    public void MineralPriceList_ThrowsException_WhenArgumentsAreInvalid()
    {
        // Arrange
        var priceList = new MineralPriceList();
        var mineral = new Tritanium();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => priceList.Add(null!, 10m));
        Assert.Throws<ArgumentException>(() => priceList.Remove(null!));
        Assert.Throws<ArgumentException>(() => priceList.Add(mineral, 0m));
        Assert.Throws<ArgumentException>(() => priceList.Add(mineral, -5m));
    }
}

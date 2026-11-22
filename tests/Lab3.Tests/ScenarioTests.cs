using Hassle.Free.Galactic.Api;
using Lab3.Calculations;
using Lab3.Calculations.MarketData;
using Lab3.Calculations.MarketData.Adapters;
using Lab3.Calculations.MarketData.Decorators;
using Lab3.Calculations.MarketData.Proxies;
using Lab3.Models.Activities;
using Lab3.Models.Facilities;
using Lab3.Models.Facilities.FacilityTypes;
using Lab3.Models.Items;
using Lab3.Models.Plans;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class ScenarioTests
{
    private const int Jita = 30000142;
    private const int Perimeter = 30000144;

    private readonly Dictionary<string, Item> _items = new Item[]
    {
        new("Tritanium", 34),
        new("Pyerite", 35),
        new("Mexallon", 36),
        new("Isogen", 37),
        new("Mechanical Parts", 3689),
        new("Construction Blocks", 3828),
        new("Titanium", 16638),
        new("Chromium", 16641),
        new("Titanium Chromide", 16654),
        new("Fusion Thruster", 11532),
        new("Venture", 32880),
        new("Prospect", 33697),
    }.ToDictionary(item => item.Name);

    private readonly Facility _jitaStation = new("Jita IV-4", new NpcStationFacilityType(), Jita);
    private readonly Facility _jitaWorks = new("Jita Works", new RaitaruFacilityType(), Jita);
    private readonly Facility _jitaForge = new("Jita Forge", new AzbelFacilityType(), Jita);
    private readonly Facility _jitaReactor = new("Jita Reactor", new TataraFacilityType(), Jita);
    private readonly Facility _perimeterYard = new("Perimeter Yard", new SotiyoFacilityType(), Perimeter);
    private readonly Facility _orbitalForge = new("OrbitalForge", new OrbitalForgeFacilityType(), Jita);

    private readonly PlanCatalog _catalog;
    private readonly ProductionCalculator _calculator;
    private readonly ProductionAssignment[] _fullProductionAssignments;

    public ScenarioTests()
    {
        _catalog = new PlanCatalog(
        [
            new Plan(
                _items["Venture"],
                1,
                [
                    new(_items["Tritanium"], 20000),
                    new(_items["Pyerite"], 5000),
                    new(_items["Mexallon"], 1500),
                    new(_items["Isogen"], 300),
                ],
                60,
                100000,
                new ManufacturingActivity(10)),
            new Plan(
                _items["Fusion Thruster"],
                1,
                [new(_items["Titanium Chromide"], 22), new(_items["Mechanical Parts"], 1)],
                20,
                10000,
                new ManufacturingActivity(2)),
            new Plan(
                _items["Prospect"],
                1,
                [new(_items["Venture"], 1), new(_items["Fusion Thruster"], 6), new(_items["Construction Blocks"], 3)],
                240,
                1000000,
                new ManufacturingActivity(2)),
            new Plan(
                _items["Titanium Chromide"],
                200,
                [new(_items["Titanium"], 100), new(_items["Chromium"], 100)],
                180,
                50000,
                new ReactionActivity()),
        ]);

        var marketData = new FixedMarketData();
        _calculator = new ProductionCalculator(_catalog, marketData, marketData);
        _fullProductionAssignments =
        [
            new(_items["Prospect"], _perimeterYard),
            new(_items["Venture"], _orbitalForge),
            new(_items["Fusion Thruster"], _jitaForge),
            new(_items["Titanium Chromide"], _orbitalForge),
        ];
    }

    [Fact(DisplayName = "Сценарий 1. Производство на NPC-станции")]
    public void VentureAtNpcStationTest()
    {
        CalculationResult result = _calculator.Calculate(new ItemStack(_items["Venture"], 1), [new(_items["Venture"], _jitaStation)]);

        AssertCalculation(
            result,
            60,
            5000,
            257000,
            new ItemStack(_items["Tritanium"], 18000),
            new ItemStack(_items["Pyerite"], 4500),
            new ItemStack(_items["Mexallon"], 1350),
            new ItemStack(_items["Isogen"], 270));
    }

    [Fact(DisplayName = "Сценарий 2. То же производство в другом сооружении")]
    public void VentureAtRaitaruTest()
    {
        CalculationResult result = _calculator.Calculate(new ItemStack(_items["Venture"], 1), [new(_items["Venture"], _jitaWorks)]);

        AssertCalculation(
            result,
            51,
            4850,
            254470,
            new ItemStack(_items["Tritanium"], 17820),
            new ItemStack(_items["Pyerite"], 4455),
            new ItemStack(_items["Mexallon"], 1337),
            new ItemStack(_items["Isogen"], 268));
    }

    [Fact(DisplayName = "Сценарий 3. Реакция")]
    public void ReactionTest()
    {
        var target = new ItemStack(_items["Titanium Chromide"], 200);

        CalculationResult atReactor = _calculator.Calculate(target, [new(_items["Titanium Chromide"], _jitaReactor)]);
        CalculationResult atWorks = _calculator.Calculate(target, [new(_items["Titanium Chromide"], _jitaWorks)]);

        AssertCalculation(
            atReactor,
            135,
            2000,
            72000,
            new ItemStack(_items["Titanium"], 100),
            new ItemStack(_items["Chromium"], 100));

        CalculationResult.Failure failure = Assert.IsType<CalculationResult.Failure>(atWorks);
        Assert.Contains("Jita Works", failure.Reason, StringComparison.Ordinal);
        Assert.Contains("does not support Reaction", failure.Reason, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "Сценарий 4. Полная производственная цепочка")]
    public void FullProductionChainTest()
    {
        CalculationResult result = _calculator.Calculate(new ItemStack(_items["Prospect"], 1), _fullProductionAssignments);

        AssertCalculation(
            result,
            399,
            85730,
            483350,
            new ItemStack(_items["Tritanium"], 17820),
            new ItemStack(_items["Pyerite"], 4455),
            new ItemStack(_items["Mexallon"], 1337),
            new ItemStack(_items["Isogen"], 268),
            new ItemStack(_items["Titanium"], 100),
            new ItemStack(_items["Chromium"], 100),
            new ItemStack(_items["Mechanical Parts"], 6),
            new ItemStack(_items["Construction Blocks"], 3));
    }

    [Fact(DisplayName = "Сценарий 5. Закупка вместо производства")]
    public void PurchaseVentureTest()
    {
        CalculationResult result = _calculator.Calculate(
            new ItemStack(_items["Prospect"], 1),
            [
                new(_items["Prospect"], _perimeterYard),
                new(_items["Fusion Thruster"], _jitaForge),
                new(_items["Titanium Chromide"], _jitaReactor),
            ]);

        AssertCalculation(
            result,
            399,
            80880,
            628880,
            new ItemStack(_items["Venture"], 1),
            new ItemStack(_items["Titanium"], 100),
            new ItemStack(_items["Chromium"], 100),
            new ItemStack(_items["Mechanical Parts"], 6),
            new ItemStack(_items["Construction Blocks"], 3));
    }

    [Fact(DisplayName = "Сценарий 6. Повторный расчёт")]
    public void RepeatedCalculationTest()
    {
        var time = new FixedTimeProvider();
        var market = new MarketApiClient(time);
        var industry = new IndustryApiClient(time);
        var api = new GalacticApiSource(market, industry, 0);
        var calculator = new ProductionCalculator(
            _catalog,
            new CachedMarketPriceSource(new MarketPriceSourceAdapter(api)),
            new CachedCostIndexSource(new CostIndexSourceAdapter(api)));
        var target = new ItemStack(_items["Prospect"], 1);

        CalculationResult first = calculator.Calculate(target, _fullProductionAssignments);
        int marketRequests = market.RequestCount;
        int industryRequests = industry.RequestCount;
        CalculationResult second = calculator.Calculate(target, _fullProductionAssignments);

        AssertSameCalculation(first, second);
        Assert.True(marketRequests > 0);
        Assert.True(industryRequests > 0);
        Assert.Equal(marketRequests, market.RequestCount);
        Assert.Equal(industryRequests, industry.RequestCount);
    }

    [Fact(DisplayName = "Сценарий 7. Журнал обращений")]
    public void CalculationJournalTest()
    {
        var time = new FixedTimeProvider();
        var market = new MarketApiClient(time);
        var industry = new IndustryApiClient(time);
        var api = new GalacticApiSource(market, industry, 0);
        var prices = new CachedMarketPriceSource(new MarketPriceSourceAdapter(api));
        var indices = new CachedCostIndexSource(new CostIndexSourceAdapter(api));
        var journal = new MarketDataJournal();
        var calculator = new ProductionCalculator(
            _catalog,
            new LoggingMarketPriceSource(prices, journal),
            new LoggingCostIndexSource(indices, journal));
        var calculatorWithoutJournal = new ProductionCalculator(_catalog, prices, indices);
        var target = new ItemStack(_items["Prospect"], 1);

        CalculationResult first = calculator.Calculate(target, _fullProductionAssignments);
        int entryCount = journal.GetEntries().Count;
        int marketRequests = market.RequestCount;
        int industryRequests = industry.RequestCount;
        CalculationResult second = calculator.Calculate(target, _fullProductionAssignments);

        Assert.Equal(marketRequests, market.RequestCount);
        Assert.Equal(industryRequests, industry.RequestCount);
        Assert.Equal(12, entryCount);
        Assert.Equal(entryCount * 2, journal.GetEntries().Count);

        CalculationResult withoutJournal = calculatorWithoutJournal.Calculate(target, _fullProductionAssignments);
        AssertSameCalculation(withoutJournal, first);
        AssertSameCalculation(withoutJournal, second);
    }

    [Fact(DisplayName = "Сценарий 8. Округление прогонов")]
    public void Scenario8()
    {
        Item chromide = _items["Titanium Chromide"];
        CalculationResult result = _calculator.Calculate(new ItemStack(chromide, 300), [new(chromide, _jitaReactor)]);

        AssertCalculation(
            result,
            270,
            4000,
            144000,
            new ItemStack(_items["Titanium"], 200),
            new ItemStack(_items["Chromium"], 200));
    }

    [Fact(DisplayName = "Сценарий 9. Прямая закупка")]
    public void Scenario9()
    {
        var target = new ItemStack(_items["Venture"], 2);

        CalculationResult result = _calculator.Calculate(target, []);

        AssertCalculation(result, 0, 0, 800000, target);
    }

    [Fact(DisplayName = "Сценарий 10. Нет цены")]
    public void Scenario10()
    {
        CalculationResult result = _calculator.Calculate(new ItemStack(_items["Prospect"], 1), []);

        CalculationResult.Failure failure = Assert.IsType<CalculationResult.Failure>(result);
        Assert.Contains("No market price found for Prospect", failure.Reason, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "Сценарий 11. Нет индекса стоимости")]
    public void Scenario11()
    {
        Item venture = _items["Venture"];
        var station = new Facility("Remote station", new NpcStationFacilityType(), 30000145);

        CalculationResult result = _calculator.Calculate(new ItemStack(venture, 1), [new(venture, station)]);

        CalculationResult.Failure failure = Assert.IsType<CalculationResult.Failure>(result);
        Assert.Contains("No cost index found for Manufacturing in solar system 30000145", failure.Reason, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "Сценарий 12. Нет чертежа")]
    public void Scenario12()
    {
        Item tritanium = _items["Tritanium"];

        CalculationResult result = _calculator.Calculate(new ItemStack(tritanium, 1), [new(tritanium, _jitaStation)]);

        CalculationResult.Failure failure = Assert.IsType<CalculationResult.Failure>(result);
        Assert.Contains("No production plan found for Tritanium", failure.Reason, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "Сценарий 13. Два назначения")]
    public void Scenario13()
    {
        Item venture = _items["Venture"];
        CalculationResult result = _calculator.Calculate(
            new ItemStack(venture, 1),
            [new(venture, _jitaStation), new(venture, _jitaWorks)]);

        CalculationResult.Failure failure = Assert.IsType<CalculationResult.Failure>(result);
        Assert.Contains("Multiple production assignments for Venture", failure.Reason, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "Сценарий 14. Объединение закупок")]
    public void Scenario14()
    {
        Item prospect = _items["Prospect"];
        Item venture = _items["Venture"];
        Item thruster = _items["Fusion Thruster"];
        Item tritanium = _items["Tritanium"];
        var activity = new ManufacturingActivity(0);
        var catalog = new PlanCatalog(
        [
            new Plan(prospect, 1, [new(venture, 1), new(thruster, 1)], 10, 100, activity),
            new Plan(venture, 1, [new(tritanium, 2)], 10, 100, activity),
            new Plan(thruster, 1, [new(tritanium, 3)], 10, 100, activity),
        ]);
        var marketData = new FixedMarketData();
        var calculator = new ProductionCalculator(catalog, marketData, marketData);

        CalculationResult result = calculator.Calculate(
            new ItemStack(prospect, 1),
            [new(prospect, _jitaStation), new(venture, _jitaStation), new(thruster, _jitaStation)]);

        AssertCalculation(result, 20, 15, 35, new ItemStack(tritanium, 5));
    }

    [Fact(DisplayName = "сценарий защита")]
    public void ScenarioDefence()
    {
        CalculationResult result = _calculator.Calculate(new ItemStack(_items["Venture"], 1), _fullProductionAssignments);

        AssertCalculation(
            result,
            54,
            4900,
            251920,
            new ItemStack(_items["Tritanium"], 17640),
            new ItemStack(_items["Pyerite"], 4410),
            new ItemStack(_items["Mexallon"], 1323),
            new ItemStack(_items["Isogen"], 265));

        result = _calculator.Calculate(new ItemStack(_items["Titanium Chromide"], 200), _fullProductionAssignments);
        AssertCalculation(
            result,
            162,
            2000,
            72000,
            new ItemStack(_items["Titanium"], 100),
            new ItemStack(_items["Chromium"], 100));
    }

    private static void AssertCalculation(
        CalculationResult result,
        decimal duration,
        decimal workCost,
        decimal totalCost,
        params ItemStack[] purchases)
    {
        CalculationResult.Success success = Assert.IsType<CalculationResult.Success>(result);
        Assert.Equal(duration, success.DurationMinutes);
        Assert.Equal(workCost, success.WorkCost);
        Assert.Equal(totalCost, success.TotalCost);
        Assert.Equal(purchases.OrderBy(stack => stack.Item.Id), success.Purchases.OrderBy(stack => stack.Item.Id));
    }

    private static void AssertSameCalculation(CalculationResult expected, CalculationResult actual)
    {
        CalculationResult.Success success = Assert.IsType<CalculationResult.Success>(expected);
        AssertCalculation(actual, success.DurationMinutes, success.WorkCost, success.TotalCost, success.Purchases.ToArray());
    }

    private sealed class FixedMarketData : IMarketPriceSource, ICostIndexSource
    {
        public decimal? FindPrice(int itemId)
        {
            return itemId switch
            {
                34 => 4,
                35 => 10,
                36 => 70,
                37 => 150,
                3689 => 9000,
                3828 => 8000,
                16638 => 300,
                16641 => 400,
                16654 => 800,
                11532 => 30000,
                32880 => 400000,
                _ => null,
            };
        }

        public decimal? FindCostIndex(int solarSystemId, ActivityKind activityKind)
        {
            if (solarSystemId == Jita)
            {
                return activityKind == ActivityKind.Manufacturing ? 0.05m : 0.04m;
            }

            if (solarSystemId == Perimeter)
            {
                return activityKind == ActivityKind.Manufacturing ? 0.08m : 0.06m;
            }

            return null;
        }
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return new DateTimeOffset(2026, 11, 10, 12, 0, 0, TimeSpan.Zero);
        }
    }
}

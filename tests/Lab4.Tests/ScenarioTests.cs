using Itmo.ObjectOrientedProgramming.Lab4.Models.FleetCommunication;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Journals;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Strategies;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Victims;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public sealed class ScenarioTests
{
    [Fact(DisplayName = "Сценарий 1. Налёт без глушения")]
    public void RaidWithoutDisruption()
    {
        Polygon polygon = CreatePolygon();
        using var journal = new OperationJournal(polygon);

        journal.Execute(new FleetJumpOrder("Кондор", polygon.AsteroidBelt));

        AssertScenario(
            polygon,
            journal,
            [
                "тик 1: Кондор: набор скорости для перехода в прыжок",
                "тик 1: Шакал: набор скорости для перехода в прыжок",
                "тик 1: Гарпия: набор скорости для перехода в прыжок",
                "тик 1: Молот: набор скорости для перехода в прыжок",
                "тик 1: Секира: набор скорости для перехода в прыжок",
                "тик 1: приказ «гиперпрыжок» принят (флот -> Астероидный пояс)",
                "тик 1: Кондор: гиперпрыжок начался",
                "тик 1: Шакал: гиперпрыжок начался",
                "тик 1: Гарпия: гиперпрыжок начался",
                "тик 1: Молот: гиперпрыжок начался",
                "тик 1: Секира: гиперпрыжок начался",
                "тик 3: Кондор: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Шакал: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Гарпия: гиперпрыжок завершён (Астероидный пояс)",
                "тик 4: назначена главная цель: Филипп",
                "тик 4: Филипп: прочность 4700 (-300)",
                "тик 4: Иван: набор скорости для перехода в прыжок",
                "тик 4: Филипп: набор скорости для перехода в прыжок",
                "тик 4: Борис: набор скорости для перехода в прыжок",
                "тик 4: Мария: набор скорости для перехода в прыжок",
                "тик 5: Филипп: прочность 4400 (-300)",
                "тик 5: Иван: гиперпрыжок начался",
                "тик 5: Филипп: гиперпрыжок начался",
                "тик 5: Борис: гиперпрыжок начался",
                "тик 5: Мария: гиперпрыжок начался",
                "тик 5: Молот: гиперпрыжок завершён (Астероидный пояс)",
                "тик 5: Секира: гиперпрыжок завершён (Астероидный пояс)",
                "тик 7: Иван: гиперпрыжок завершён (Станция), полигон покинут",
                "тик 7: Филипп: гиперпрыжок завершён (Станция), полигон покинут",
                "тик 7: Борис: гиперпрыжок завершён (Станция), полигон покинут",
                "тик 9: Мария: гиперпрыжок завершён (Станция), полигон покинут",
                "---",
                "уничтожены: никто",
                "спаслись: Иван, Филипп, Борис, Мария",
                "ущерб: 0",
                "длительность: 9",
            ]);
    }

    [Fact(DisplayName = "Сценарий 2. Сначала дорогие")]
    public void HighestPriceFirst()
    {
        Polygon polygon = CreatePolygon();
        using var journal = new OperationJournal(polygon);

        JumpToBelt(polygon, journal);
        journal.Execute(new DisruptEngineOrder("Кондор", "Шакал", "Филипп"));
        journal.Execute(new DisruptEngineOrder("Кондор", "Гарпия", "Борис"));
        journal.Execute(new DisruptEngineOrder("Кондор", "Кондор", "Мария"));

        AssertScenario(
            polygon,
            journal,
            [
                "тик 1: Кондор: набор скорости для перехода в прыжок",
                "тик 1: Шакал: набор скорости для перехода в прыжок",
                "тик 1: Гарпия: набор скорости для перехода в прыжок",
                "тик 1: Молот: набор скорости для перехода в прыжок",
                "тик 1: Секира: набор скорости для перехода в прыжок",
                "тик 1: приказ «гиперпрыжок» принят (флот -> Астероидный пояс)",
                "тик 1: Кондор: гиперпрыжок начался",
                "тик 1: Шакал: гиперпрыжок начался",
                "тик 1: Гарпия: гиперпрыжок начался",
                "тик 1: Молот: гиперпрыжок начался",
                "тик 1: Секира: гиперпрыжок начался",
                "тик 3: Кондор: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Шакал: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Гарпия: гиперпрыжок завершён (Астероидный пояс)",
                "тик 4: попытка глушения двигателя Шакал -> Филипп: успех",
                "тик 4: Филипп: сбой двигателя",
                "тик 4: попытка глушения двигателя Гарпия -> Борис: успех",
                "тик 4: Борис: сбой двигателя",
                "тик 4: попытка глушения двигателя Кондор -> Мария: успех",
                "тик 4: Мария: сбой двигателя",
                "тик 4: назначена главная цель: Филипп",
                "тик 4: Иван: набор скорости для перехода в прыжок",
                "тик 5: Иван: гиперпрыжок начался",
                "тик 5: Молот: гиперпрыжок завершён (Астероидный пояс)",
                "тик 5: Секира: гиперпрыжок завершён (Астероидный пояс)",
                "тик 6: Филипп: прочность 3800 (-1200)",
                "тик 7: Филипп: прочность 2600 (-1200)",
                "тик 7: Иван: гиперпрыжок завершён (Станция), полигон покинут",
                "тик 8: Филипп: прочность 1400 (-1200)",
                "тик 9: Филипп: прочность 200 (-1200)",
                "тик 10: Филипп: прочность 0 (-1200)",
                "тик 10: корабль уничтожен: Филипп",
                "тик 11: назначена главная цель: Борис",
                "тик 11: Борис: прочность 3700 (-1300)",
                "тик 12: Борис: прочность 2400 (-1300)",
                "тик 13: Борис: прочность 1100 (-1300)",
                "тик 14: Борис: прочность 0 (-1300)",
                "тик 14: корабль уничтожен: Борис",
                "тик 15: назначена главная цель: Мария",
                "тик 15: Мария: прочность 1600 (-1400)",
                "тик 16: Мария: прочность 200 (-1400)",
                "тик 17: Мария: прочность 0 (-1400)",
                "тик 17: корабль уничтожен: Мария",
                "---",
                "уничтожены: Филипп, Борис, Мария",
                "спаслись: Иван",
                "ущерб: 7200000",
                "длительность: 17",
            ]);
    }

    [Fact(DisplayName = "Сценарий 3. Сначала малого тоннажа")]
    public void LowestTonnageFirst()
    {
        Polygon polygon = CreatePolygon(new LowestTonnageFirstStrategy());
        using var journal = new OperationJournal(polygon);

        JumpToBelt(polygon, journal);
        journal.Execute(new DisruptEngineOrder("Кондор", "Шакал", "Иван"));
        journal.Execute(new DisruptEngineOrder("Кондор", "Гарпия", "Филипп"));
        journal.Execute(new DisruptEngineOrder("Кондор", "Кондор", "Борис"));

        AssertScenario(
            polygon,
            journal,
            [
                "тик 1: Кондор: набор скорости для перехода в прыжок",
                "тик 1: Шакал: набор скорости для перехода в прыжок",
                "тик 1: Гарпия: набор скорости для перехода в прыжок",
                "тик 1: Молот: набор скорости для перехода в прыжок",
                "тик 1: Секира: набор скорости для перехода в прыжок",
                "тик 1: приказ «гиперпрыжок» принят (флот -> Астероидный пояс)",
                "тик 1: Кондор: гиперпрыжок начался",
                "тик 1: Шакал: гиперпрыжок начался",
                "тик 1: Гарпия: гиперпрыжок начался",
                "тик 1: Молот: гиперпрыжок начался",
                "тик 1: Секира: гиперпрыжок начался",
                "тик 3: Кондор: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Шакал: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Гарпия: гиперпрыжок завершён (Астероидный пояс)",
                "тик 4: попытка глушения двигателя Шакал -> Иван: успех",
                "тик 4: Иван: сбой двигателя",
                "тик 4: попытка глушения двигателя Гарпия -> Филипп: успех",
                "тик 4: Филипп: сбой двигателя",
                "тик 4: попытка глушения двигателя Кондор -> Борис: успех",
                "тик 4: Борис: сбой двигателя",
                "тик 4: назначена главная цель: Иван",
                "тик 4: Мария: набор скорости для перехода в прыжок",
                "тик 5: Мария: гиперпрыжок начался",
                "тик 5: Молот: гиперпрыжок завершён (Астероидный пояс)",
                "тик 5: Секира: гиперпрыжок завершён (Астероидный пояс)",
                "тик 6: Иван: прочность 1800 (-1200)",
                "тик 7: Иван: прочность 600 (-1200)",
                "тик 8: Иван: прочность 0 (-1200)",
                "тик 8: корабль уничтожен: Иван",
                "тик 9: назначена главная цель: Филипп",
                "тик 9: Филипп: прочность 3700 (-1300)",
                "тик 9: Мария: гиперпрыжок завершён (Станция), полигон покинут",
                "тик 10: Филипп: прочность 2400 (-1300)",
                "тик 11: Филипп: прочность 1100 (-1300)",
                "тик 12: Филипп: прочность 0 (-1300)",
                "тик 12: корабль уничтожен: Филипп",
                "тик 13: назначена главная цель: Борис",
                "тик 13: Борис: прочность 3600 (-1400)",
                "тик 14: Борис: прочность 2200 (-1400)",
                "тик 15: Борис: прочность 800 (-1400)",
                "тик 16: Борис: прочность 0 (-1400)",
                "тик 16: корабль уничтожен: Борис",
                "---",
                "уничтожены: Иван, Филипп, Борис",
                "спаслись: Мария",
                "ущерб: 6400000",
                "длительность: 16",
            ]);
    }

    [Fact(DisplayName = "Сценарий 4. Откат глушения")]
    public void UndoDisruption()
    {
        Polygon polygon = CreatePolygon();
        using var journal = new OperationJournal(polygon);

        JumpToBelt(polygon, journal);
        journal.Execute(new DisruptEngineOrder("Кондор", "Шакал", "Филипп"));
        journal.Execute(new DisruptEngineOrder("Кондор", "Гарпия", "Борис"));
        journal.Execute(new DisruptEngineOrder("Кондор", "Кондор", "Мария"));
        ProcessUntil(polygon, 6);
        journal.UndoLast();

        AssertScenario(
            polygon,
            journal,
            [
                "тик 1: Кондор: набор скорости для перехода в прыжок",
                "тик 1: Шакал: набор скорости для перехода в прыжок",
                "тик 1: Гарпия: набор скорости для перехода в прыжок",
                "тик 1: Молот: набор скорости для перехода в прыжок",
                "тик 1: Секира: набор скорости для перехода в прыжок",
                "тик 1: приказ «гиперпрыжок» принят (флот -> Астероидный пояс)",
                "тик 1: Кондор: гиперпрыжок начался",
                "тик 1: Шакал: гиперпрыжок начался",
                "тик 1: Гарпия: гиперпрыжок начался",
                "тик 1: Молот: гиперпрыжок начался",
                "тик 1: Секира: гиперпрыжок начался",
                "тик 3: Кондор: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Шакал: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Гарпия: гиперпрыжок завершён (Астероидный пояс)",
                "тик 4: попытка глушения двигателя Шакал -> Филипп: успех",
                "тик 4: Филипп: сбой двигателя",
                "тик 4: попытка глушения двигателя Гарпия -> Борис: успех",
                "тик 4: Борис: сбой двигателя",
                "тик 4: приказ откатан: состояние восстановлено по снимку",
                "тик 4: назначена главная цель: Филипп",
                "тик 4: Филипп: прочность 4900 (-100)",
                "тик 4: Иван: набор скорости для перехода в прыжок",
                "тик 4: Мария: набор скорости для перехода в прыжок",
                "тик 5: Филипп: прочность 4800 (-100)",
                "тик 5: Иван: гиперпрыжок начался",
                "тик 5: Мария: гиперпрыжок начался",
                "тик 5: Молот: гиперпрыжок завершён (Астероидный пояс)",
                "тик 5: Секира: гиперпрыжок завершён (Астероидный пояс)",
                "тик 6: Филипп: прочность 3500 (-1300)",
                "тик 7: Филипп: прочность 2200 (-1300)",
                "тик 7: Иван: гиперпрыжок завершён (Станция), полигон покинут",
                "тик 8: Филипп: прочность 900 (-1300)",
                "тик 9: Филипп: прочность 0 (-1300)",
                "тик 9: корабль уничтожен: Филипп",
                "тик 9: Мария: гиперпрыжок завершён (Станция), полигон покинут",
                "тик 10: назначена главная цель: Борис",
                "тик 10: Борис: прочность 3600 (-1400)",
                "тик 11: Борис: прочность 2200 (-1400)",
                "тик 12: Борис: прочность 800 (-1400)",
                "тик 13: Борис: прочность 0 (-1400)",
                "тик 13: корабль уничтожен: Борис",
                "---",
                "уничтожены: Филипп, Борис",
                "спаслись: Иван, Мария",
                "ущерб: 6000000",
                "длительность: 13",
            ]);
    }

    [Fact(DisplayName = "Сценарий 5. Отказы и кадровые приказы")]
    public void RejectionsAndAssignments()
    {
        Polygon polygon = CreatePolygon(sekiraAcceptsFleetJump: false);
        using var journal = new OperationJournal(polygon);

        JumpToBelt(polygon, journal);
        journal.Execute(new DisruptEngineOrder("Гарпия", "Гарпия", "Филипп"));
        journal.Execute(new DisruptEngineOrder("Кондор", "Молот", "Филипп"));
        ProcessUntil(polygon, 6);
        journal.Execute(new DisruptEngineOrder("Кондор", "Шакал", "Иван"));
        journal.Execute(new AssignSquadronOrder("Кондор", "Секира", "Перехват"));
        journal.Execute(new AssignSquadronLeaderOrder("Кондор", "Удар", "Секира"));
        journal.Execute(new AssignSquadronLeaderOrder("Кондор", "Перехват", "Секира"));

        AssertScenario(
            polygon,
            journal,
            [
                "тик 1: Секира: гиперпрыжок пропущен по настройке приёма",
                "тик 1: Кондор: набор скорости для перехода в прыжок",
                "тик 1: Шакал: набор скорости для перехода в прыжок",
                "тик 1: Гарпия: набор скорости для перехода в прыжок",
                "тик 1: Молот: набор скорости для перехода в прыжок",
                "тик 1: приказ «гиперпрыжок» принят (флот -> Астероидный пояс)",
                "тик 1: Кондор: гиперпрыжок начался",
                "тик 1: Шакал: гиперпрыжок начался",
                "тик 1: Гарпия: гиперпрыжок начался",
                "тик 1: Молот: гиперпрыжок начался",
                "тик 3: Кондор: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Шакал: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Гарпия: гиперпрыжок завершён (Астероидный пояс)",
                "тик 4: приказ «глушение двигателя» отклонён: глушение приказывают командир флота или лидер эскадрильи",
                "тик 4: приказ «глушение двигателя» отклонён: исполнитель не оснащён модуляторами глушения",
                "тик 4: назначена главная цель: Филипп",
                "тик 4: Филипп: прочность 4700 (-300)",
                "тик 4: Иван: набор скорости для перехода в прыжок",
                "тик 4: Филипп: набор скорости для перехода в прыжок",
                "тик 4: Борис: набор скорости для перехода в прыжок",
                "тик 4: Мария: набор скорости для перехода в прыжок",
                "тик 5: Филипп: прочность 4400 (-300)",
                "тик 5: Иван: гиперпрыжок начался",
                "тик 5: Филипп: гиперпрыжок начался",
                "тик 5: Борис: гиперпрыжок начался",
                "тик 5: Мария: гиперпрыжок начался",
                "тик 5: Молот: гиперпрыжок завершён (Астероидный пояс)",
                "тик 6: приказ «глушение двигателя» отклонён: цель в гиперпрыжке",
                "тик 6: Секира: назначена эскадрилья Перехват (была Удар)",
                "тик 6: приказ «назначить лидера эскадрильи» отклонён: пилот не состоит в этой эскадрилье",
                "тик 6: Секира: назначен лидером эскадрильи Перехват",
                "тик 7: Иван: гиперпрыжок завершён (Станция), полигон покинут",
                "тик 7: Филипп: гиперпрыжок завершён (Станция), полигон покинут",
                "тик 7: Борис: гиперпрыжок завершён (Станция), полигон покинут",
                "тик 9: Мария: гиперпрыжок завершён (Станция), полигон покинут",
                "---",
                "уничтожены: никто",
                "спаслись: Иван, Филипп, Борис, Мария",
                "ущерб: 0",
                "длительность: 9",
            ]);
    }

    [Fact(DisplayName = "Сценарий 6. Снятие глушения")]
    public void ReleaseDisruption()
    {
        Polygon polygon = CreatePolygon();
        using var journal = new OperationJournal(polygon);

        JumpToBelt(polygon, journal);
        journal.Execute(new DisruptEngineOrder("Кондор", "Шакал", "Филипп"));
        journal.Execute(new DisruptEngineOrder("Кондор", "Гарпия", "Борис"));
        journal.Execute(new DisruptEngineOrder("Кондор", "Кондор", "Мария"));
        ProcessUntil(polygon, 10);
        journal.Execute(new ReleaseDisruptionOrder("Кондор", "Кондор"));

        AssertScenario(
            polygon,
            journal,
            [
                "тик 1: Кондор: набор скорости для перехода в прыжок",
                "тик 1: Шакал: набор скорости для перехода в прыжок",
                "тик 1: Гарпия: набор скорости для перехода в прыжок",
                "тик 1: Молот: набор скорости для перехода в прыжок",
                "тик 1: Секира: набор скорости для перехода в прыжок",
                "тик 1: приказ «гиперпрыжок» принят (флот -> Астероидный пояс)",
                "тик 1: Кондор: гиперпрыжок начался",
                "тик 1: Шакал: гиперпрыжок начался",
                "тик 1: Гарпия: гиперпрыжок начался",
                "тик 1: Молот: гиперпрыжок начался",
                "тик 1: Секира: гиперпрыжок начался",
                "тик 3: Кондор: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Шакал: гиперпрыжок завершён (Астероидный пояс)",
                "тик 3: Гарпия: гиперпрыжок завершён (Астероидный пояс)",
                "тик 4: попытка глушения двигателя Шакал -> Филипп: успех",
                "тик 4: Филипп: сбой двигателя",
                "тик 4: попытка глушения двигателя Гарпия -> Борис: успех",
                "тик 4: Борис: сбой двигателя",
                "тик 4: попытка глушения двигателя Кондор -> Мария: успех",
                "тик 4: Мария: сбой двигателя",
                "тик 4: назначена главная цель: Филипп",
                "тик 4: Иван: набор скорости для перехода в прыжок",
                "тик 5: Иван: гиперпрыжок начался",
                "тик 5: Молот: гиперпрыжок завершён (Астероидный пояс)",
                "тик 5: Секира: гиперпрыжок завершён (Астероидный пояс)",
                "тик 6: Филипп: прочность 3800 (-1200)",
                "тик 7: Филипп: прочность 2600 (-1200)",
                "тик 7: Иван: гиперпрыжок завершён (Станция), полигон покинут",
                "тик 8: Филипп: прочность 1400 (-1200)",
                "тик 9: Филипп: прочность 200 (-1200)",
                "тик 10: Кондор: глушение снято, двигатель цели работает",
                "тик 10: Филипп: прочность 0 (-1300)",
                "тик 10: корабль уничтожен: Филипп",
                "тик 11: назначена главная цель: Борис",
                "тик 11: Борис: прочность 3600 (-1400)",
                "тик 11: Мария: набор скорости для перехода в прыжок",
                "тик 12: Борис: прочность 2200 (-1400)",
                "тик 12: Мария: гиперпрыжок начался",
                "тик 13: Борис: прочность 800 (-1400)",
                "тик 14: Борис: прочность 0 (-1400)",
                "тик 14: корабль уничтожен: Борис",
                "тик 16: Мария: гиперпрыжок завершён (Станция), полигон покинут",
                "---",
                "уничтожены: Филипп, Борис",
                "спаслись: Иван, Мария",
                "ущерб: 6000000",
                "длительность: 16",
            ]);
    }

    [Fact(DisplayName = "Сценарий 7. Отмена перевода лидера")]
    public void UndoLeaderTransfer()
    {
        Polygon polygon = CreatePolygon();
        using var journal = new OperationJournal(polygon);

        journal.Execute(new AssignSquadronOrder("Кондор", "Шакал", "Удар"));
        Assert.Null(polygon.Pirates.Squadrons.Single(s => s.Name == "Перехват").Leader);
        Assert.Contains(polygon.Pirates.Squadrons.Single(s => s.Name == "Удар").Pilots, p => p.Callsign == "Шакал");

        polygon.ProcessTick();
        journal.UndoLast();

        Assert.Equal(2, polygon.CurrentTick);
        Assert.Equal("Шакал", polygon.Pirates.Squadrons.Single(s => s.Name == "Перехват").Leader?.Callsign);
        Assert.DoesNotContain(polygon.Pirates.Squadrons.Single(s => s.Name == "Удар").Pilots, p => p.Callsign == "Шакал");
        Assert.Equal(
            [
                "тик 1: Шакал: назначена эскадрилья Удар (была Перехват)",
                "тик 2: Шакал: назначена эскадрилья Перехват (была Удар)",
            ],
            journal.Lines);
    }

    [Fact(DisplayName = "Сценарий 8. Глушение прерывает разгон")]
    public void DisruptionInterruptsAcceleration()
    {
        Polygon polygon = CreatePolygon();
        using var journal = new OperationJournal(polygon);
        JumpToBelt(polygon, journal);
        polygon.ProcessTick();
        ShipInOperation ivan = polygon.VictimShips.Single(ship => ship.Name == "Иван");
        Assert.Equal(ShipStatus.Accelerating, ivan.Status);

        journal.Execute(new DisruptEngineOrder("Кондор", "Шакал", "Иван"));
        polygon.ProcessTick();

        Assert.Equal(ShipStatus.EngineDisrupted, ivan.Status);
        Assert.Equal(polygon.AsteroidBelt, ivan.Location);
        Assert.Null(ivan.Destination);
        Assert.Contains("тик 5: Иван: сбой двигателя (набор скорости прерван)", journal.Lines);
        Assert.DoesNotContain("тик 5: Иван: гиперпрыжок начался", journal.Lines);
    }

    [Fact(DisplayName = "Сценарий 9. Переключение глушения на другую цель")]
    public void SwitchingDisruptionReleasesPreviousTarget()
    {
        Polygon polygon = CreatePolygon();
        using var journal = new OperationJournal(polygon);
        JumpToBelt(polygon, journal);
        journal.Execute(new DisruptEngineOrder("Кондор", "Шакал", "Иван"));
        polygon.ProcessTick();

        journal.Execute(new DisruptEngineOrder("Кондор", "Шакал", "Филипп"));
        polygon.ProcessTick();
        ShipInOperation ivan = polygon.VictimShips.Single(ship => ship.Name == "Иван");
        Assert.Equal(ShipStatus.OnPosition, ivan.Status);
        polygon.ProcessTick();

        Assert.Equal("Филипп", polygon.FindDisruptedVictim("Шакал"));
        ShipInOperation philipp = polygon.VictimShips.Single(ship => ship.Name == "Филипп");
        Assert.Equal(ShipStatus.EngineDisrupted, philipp.Status);
        Assert.Equal(polygon.AsteroidBelt, philipp.Location);
        Assert.Equal(ShipStatus.Accelerating, ivan.Status);
        Assert.Contains("тик 6: Иван: набор скорости для перехода в прыжок", journal.Lines);
    }

    [Fact(DisplayName = "Сценарий 10. Попытка заглушить занятую цель")]
    public void RejectedDisruptionPreservesBothTargets()
    {
        Polygon polygon = CreatePolygon();
        using var journal = new OperationJournal(polygon);
        JumpToBelt(polygon, journal);
        journal.Execute(new DisruptEngineOrder("Кондор", "Шакал", "Иван"));
        journal.Execute(new DisruptEngineOrder("Кондор", "Гарпия", "Борис"));

        OrderResult result = journal.Execute(new DisruptEngineOrder("Кондор", "Гарпия", "Иван"));

        Assert.Equal("цель уже заглушена другим перехватчиком", Assert.IsType<OrderResult.Rejected>(result).Reason);
        Assert.Equal("Иван", polygon.FindDisruptedVictim("Шакал"));
        Assert.Equal("Борис", polygon.FindDisruptedVictim("Гарпия"));
    }

    [Fact(DisplayName = "Сценарий 11. Прыжок эскадрильи при отключённом приёме флотового приказа")]
    public void SquadronJumpIgnoresFleetJumpSetting()
    {
        Polygon polygon = CreatePolygon(sekiraAcceptsFleetJump: false);
        using var journal = new OperationJournal(polygon);

        journal.Execute(new SquadronJumpOrder("Молот", "Удар", polygon.AsteroidBelt));
        ProcessUntil(polygon, 6);

        foreach (string callsign in new[] { "Молот", "Секира" })
        {
            Assert.Contains($"тик 1: {callsign}: гиперпрыжок начался", journal.Lines);
            Assert.Contains($"тик 5: {callsign}: гиперпрыжок завершён (Астероидный пояс)", journal.Lines);
            Assert.Equal(polygon.AsteroidBelt, polygon.PirateShips.Single(ship => ship.Name == callsign).Location);
        }

        foreach (Pilot pilot in polygon.Pirates.Squadrons.Single(s => s.Name == "Перехват").Pilots)
        {
            Assert.Equal(polygon.RallyPoint, polygon.PirateShips.Single(ship => ship.Name == pilot.Callsign).Location);
        }
    }

    [Fact(DisplayName = "Сценарий 12. Отклонённый приказ не мешает отменить перевод")]
    public void UndoSkipsRejectedOrder()
    {
        Polygon polygon = CreatePolygon();
        using var journal = new OperationJournal(polygon);
        journal.Execute(new AssignSquadronOrder("Кондор", "Секира", "Перехват"));
        OrderResult result = journal.Execute(new AssignSquadronLeaderOrder("Кондор", "Удар", "Секира"));
        Assert.IsType<OrderResult.Rejected>(result);

        journal.UndoLast();

        Assert.Contains(polygon.Pirates.Squadrons.Single(s => s.Name == "Удар").Pilots, p => p.Callsign == "Секира");
        Assert.Equal(
            [
                "тик 1: Секира: назначена эскадрилья Перехват (была Удар)",
                "тик 1: приказ «назначить лидера эскадрильи» отклонён: пилот не состоит в этой эскадрилье",
                "тик 1: Секира: назначена эскадрилья Удар (была Перехват)",
            ],
            journal.Lines);
    }

    [Fact(DisplayName = "Сценарий 13. Отписка одного из двух наблюдателей")]
    public void UnsubscribingStopsOnlyOneObserver()
    {
        Polygon polygon = CreatePolygon();
        using var journal = new OperationJournal(polygon);
        var firstEvents = new List<TickEvent>();
        var secondEvents = new List<TickEvent>();
        using IDisposable first = polygon.Subscribe(firstEvents.Add);
        using IDisposable second = polygon.Subscribe(secondEvents.Add);

        journal.Execute(new FleetJumpOrder("Кондор", polygon.AsteroidBelt));
        Assert.Contains(new TickEvent.AccelerationStarted(1, "Кондор"), firstEvents);
        Assert.Equal(firstEvents, secondEvents);
        int countBeforeUnsubscribe = firstEvents.Count;

        first.Dispose();
        polygon.ProcessTick();

        Assert.Equal(countBeforeUnsubscribe, firstEvents.Count);
        Assert.DoesNotContain(firstEvents, e => e is TickEvent.JumpStarted);
        Assert.Contains(new TickEvent.JumpStarted(1, "Кондор"), secondEvents);
    }

    [Fact(DisplayName = "Сценарий 14. Часть эскадрильи уже летит к цели")]
    public void SquadronJumpKeepsExistingFlight()
    {
        Polygon polygon = CreatePolygon(sekiraAcceptsFleetJump: false);
        using var journal = new OperationJournal(polygon);
        journal.Execute(new FleetJumpOrder("Кондор", polygon.AsteroidBelt));
        polygon.ProcessTick();

        OrderResult result = journal.Execute(new SquadronJumpOrder("Молот", "Удар", polygon.AsteroidBelt));
        ProcessUntil(polygon, 7);

        Assert.IsType<OrderResult.Accepted>(result);
        Assert.Contains("тик 2: Секира: гиперпрыжок начался", journal.Lines);
        Assert.Contains("тик 5: Молот: гиперпрыжок завершён (Астероидный пояс)", journal.Lines);
        Assert.Contains("тик 6: Секира: гиперпрыжок завершён (Астероидный пояс)", journal.Lines);
    }

    private static Polygon CreatePolygon(ITargetSelectionStrategy? strategy = null, bool sekiraAcceptsFleetJump = true)
    {
        var seeker = new PirateShip("Seeker", 6, 50_000, 100, true);
        var harbinger = new PirateShip("Harbinger", 3, 400_000, 600, false);
        var commander = new Pilot("Кондор", seeker);
        var interceptorLeader = new Pilot("Шакал", seeker);
        var strikerLeader = new Pilot("Молот", harbinger);
        var pirates = new PirateFleet(
            [
                new("Перехват", [commander, interceptorLeader, new Pilot("Гарпия", seeker)], interceptorLeader),
                new("Удар", [strikerLeader, new Pilot("Секира", harbinger, sekiraAcceptsFleetJump)], strikerLeader),
            ],
            commander);

        var prospect = new VictimShip("Prospect", 4, 60_000, 5000, 3_000_000);
        var victims = new VictimFleet(
            [
                new Victim("Иван", new VictimShip("Venture", 4, 40_000, 3000, 400_000)),
                new Victim("Филипп", prospect),
                new Victim("Борис", prospect),
                new Victim("Мария", new VictimShip("Epithal", 2, 300_000, 3000, 1_200_000)),
            ]);

        return new Polygon(pirates, victims, new Headquarters(strategy ?? new HighestPriceFirstStrategy(), []));
    }

    private static void JumpToBelt(Polygon polygon, OperationJournal journal)
    {
        journal.Execute(new FleetJumpOrder("Кондор", polygon.AsteroidBelt));
        ProcessUntil(polygon, 4);
    }

    private static void ProcessUntil(Polygon polygon, int tick)
    {
        while (!polygon.IsComplete && polygon.CurrentTick < tick)
        {
            polygon.ProcessTick();
        }
    }

    private static void AssertScenario(Polygon polygon, OperationJournal journal, string[] expected)
    {
        ProcessUntil(polygon, 30);
        OperationResult result = Assert.IsType<OperationResult>(polygon.Result);
        string[] actual =
        [
            .. journal.Lines,
            "---",
            $"уничтожены: {(result.Destroyed.Count == 0 ? "никто" : string.Join(", ", result.Destroyed))}",
            $"спаслись: {(result.Escaped.Count == 0 ? "никто" : string.Join(", ", result.Escaped))}",
            $"ущерб: {result.Damage}",
            $"длительность: {result.Duration}",
        ];

        Assert.Equal(expected, actual);
    }
}

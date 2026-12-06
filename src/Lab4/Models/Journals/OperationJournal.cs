using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Journals;

public sealed class OperationJournal : IDisposable
{
    private readonly Polygon _polygon;
    private readonly IDisposable _subscription;
    private readonly List<string> _lines = [];
    private readonly Stack<(IOrder Order, Action Undo)> _history = [];
    private bool _disposed;

    public OperationJournal(Polygon polygon)
    {
        ArgumentNullException.ThrowIfNull(polygon);

        _polygon = polygon;
        Lines = _lines.AsReadOnly();
        _subscription = polygon.Subscribe(Record);
    }

    public IReadOnlyList<string> Lines { get; }

    public OrderResult Execute(IOrder order)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(order);

        int lineCount = _lines.Count;
        Polygon.Snapshot? snapshot = order.RequiresSnapshot ? _polygon.CreateSnapshot() : null;
        OrderResult result = order.Execute(_polygon);
        if (result is OrderResult.Accepted accepted)
        {
            Action undo = snapshot is null
                ? accepted.Undo ?? throw new InvalidOperationException("Приказ не предоставил обратную операцию.")
                : () => RestoreSnapshot(snapshot, lineCount);
            _history.Push((order, undo));
        }
        else if (result is OrderResult.Rejected rejected)
        {
            AddLine(_polygon.CurrentTick, $"приказ «{order.Name}» отклонён: {rejected.Reason}");
        }

        return result;
    }

    public void UndoLast()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        _history.Peek().Undo();
        _history.Pop();
    }

    public void Dispose()
    {
        _disposed = true;
        _subscription.Dispose();
    }

    private void RestoreSnapshot(Polygon.Snapshot snapshot, int lineCount)
    {
        _polygon.RestoreSnapshot(snapshot);
        _lines.RemoveRange(lineCount, _lines.Count - lineCount);
        AddLine(_polygon.CurrentTick, "приказ откатан: состояние восстановлено по снимку");
    }

    private void Record(TickEvent tickEvent)
    {
        int tick = tickEvent.Tick;
        string ship = tickEvent.ShipName;

        switch (tickEvent)
        {
            case TickEvent.AccelerationStarted:
                AddLine(tick, $"{ship}: набор скорости для перехода в прыжок");
                break;
            case TickEvent.JumpStarted:
                AddLine(tick, $"{ship}: гиперпрыжок начался");
                break;
            case TickEvent.JumpCompleted arrival:
                string arrivalSuffix = arrival.HasEscaped ? ", полигон покинут" : string.Empty;
                AddLine(tick, $"{ship}: гиперпрыжок завершён ({arrival.Destination.Name}){arrivalSuffix}");
                break;
            case TickEvent.JumpSkipped:
                AddLine(tick, $"{ship}: гиперпрыжок пропущен по настройке приёма");
                break;
            case TickEvent.JumpOrderAccepted jump when jump.Squadron is not null:
                AddLine(tick, $"приказ «гиперпрыжок» принят (эскадрилья {jump.Squadron} -> {jump.Destination.Name})");
                break;
            case TickEvent.JumpOrderAccepted jump:
                AddLine(tick, $"приказ «гиперпрыжок» принят (флот -> {jump.Destination.Name})");
                break;
            case TickEvent.EngineDisrupted engine:
                string disruptionSuffix = engine.InterruptedAcceleration ? " (набор скорости прерван)" : string.Empty;
                AddLine(tick, $"попытка глушения двигателя {engine.Executor} -> {ship}: успех");
                AddLine(tick, $"{ship}: сбой двигателя{disruptionSuffix}");
                break;
            case TickEvent.DisruptionReleased:
                AddLine(tick, $"{ship}: глушение снято, двигатель цели работает");
                break;
            case TickEvent.MainTargetAssigned:
                AddLine(tick, $"назначена главная цель: {ship}");
                break;
            case TickEvent.DamageReceived damage:
                AddLine(tick, $"{ship}: прочность {damage.RemainingHealth} (-{damage.Damage})");
                break;
            case TickEvent.ShipDestroyed:
                AddLine(tick, $"корабль уничтожен: {ship}");
                break;
            case TickEvent.SquadronAssigned assignment:
                AddLine(tick, $"{ship}: назначена эскадрилья {assignment.Squadron} (была {assignment.PreviousSquadron})");
                break;
            case TickEvent.SquadronLeaderAssigned leader:
                AddLine(tick, $"{ship}: назначен лидером эскадрильи {leader.Squadron}");
                break;
            case TickEvent.SquadronLeaderRemoved leader:
                AddLine(tick, $"{ship}: снят с должности лидера эскадрильи {leader.Squadron}");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(tickEvent));
        }
    }

    private void AddLine(int tick, string line) => _lines.Add($"тик {tick}: {line}");
}

using Core.Domain;
using Core.Repositories;
using Core.Scenarios;
using Core.Session;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class ScenarioTests
{
    private readonly Pilot _ivan = new(Guid.NewGuid(), "Иван", "ivan", "1234");
    private readonly Pilot _maria = new(Guid.NewGuid(), "Мария", "maria", "4321");
    private readonly Pilot _boris = new(Guid.NewGuid(), "Борис", "boris", "5678");

    private readonly MockPilotRepository _pilots;
    private readonly MockPetitionRepository _petitions = new();

    public ScenarioTests()
    {
        _pilots = new MockPilotRepository(_ivan, _maria, _boris);
    }

    [Fact(DisplayName = "Сценарий 1. Вход")]
    public async Task LoginTest()
    {
        var validSession = new CurrentPilotManager();
        var invalidSession = new CurrentPilotManager();

        LoginResult validResult = await new LoginCommandHandler(_pilots, validSession)
            .Handle(new LoginCommand("ivan", "1234"), CancellationToken.None);
        LoginResult invalidResult = await new LoginCommandHandler(_pilots, invalidSession)
            .Handle(new LoginCommand("ivan", "0000"), CancellationToken.None);

        LoginResult.Success success = Assert.IsType<LoginResult.Success>(validResult);
        Assert.Equal(_ivan, success.Pilot);
        Assert.Equal(_ivan, validSession.Pilot);

        Assert.IsType<LoginResult.InvalidCredentials>(invalidResult);
        Assert.Null(invalidSession.Pilot);
    }

    [Fact(DisplayName = "Сценарий 2. Петиция без входа")]
    public async Task OpenPetitionWithoutSessionTest()
    {
        var session = new CurrentPilotManager();

        OpenPetitionResult result = await new OpenPetitionCommandHandler(_petitions, session)
            .Handle(new OpenPetitionCommand("Выделить Venture"), CancellationToken.None);

        Assert.IsType<OpenPetitionResult.SessionNotOpened>(result);
        Assert.Empty(_petitions.GetAll());
    }

    [Fact(DisplayName = "Сценарий 3. Открытие петиций")]
    public async Task OpenPetitionsTest()
    {
        CurrentPilotManager session = await LoginAsync("ivan", "1234");
        var handler = new OpenPetitionCommandHandler(_petitions, session);

        OpenPetitionResult first = await handler.Handle(
            new OpenPetitionCommand("Выделить Venture"),
            CancellationToken.None);
        OpenPetitionResult second = await handler.Handle(
            new OpenPetitionCommand("Закрыть доступ на швартовку для Blood Rider Pirates"),
            CancellationToken.None);
        OpenPetitionResult third = await handler.Handle(
            new OpenPetitionCommand("   "),
            CancellationToken.None);

        Assert.IsType<OpenPetitionResult.Success>(first);
        Assert.IsType<OpenPetitionResult.Success>(second);
        Assert.IsType<OpenPetitionResult.EmptyTopic>(third);

        IReadOnlyList<Petition> saved = _petitions.GetAll();
        Assert.Equal(2, saved.Count);
        Assert.All(saved, petition =>
        {
            Assert.Equal(_ivan, petition.Author);
            Assert.Equal(PetitionStatus.Pending, petition.Status);
        });
    }

    [Fact(DisplayName = "Сценарий 4. Рассмотрение")]
    public async Task ReviewPetitionsTest()
    {
        CurrentPilotManager ivanSession = await LoginAsync("ivan", "1234");
        await OpenPetitionAsync(ivanSession, "Выделить Venture");
        await OpenPetitionAsync(ivanSession, "Закрыть доступ на швартовку для Blood Rider Pirates");

        CurrentPilotManager mariaSession = await LoginAsync("maria", "4321");
        IReadOnlyList<PendingPetition> pending = await new GetPendingPetitionsQueryHandler(_petitions)
            .Handle(new GetPendingPetitionsQuery(), CancellationToken.None);

        Assert.Equal(2, pending.Count);
        Assert.All(pending, petition => Assert.Equal(_ivan.CallSign, petition.AuthorCallSign));

        ReviewPetitionResult acceptResult = await new AcceptPetitionCommandHandler(_petitions, mariaSession)
            .Handle(new AcceptPetitionCommand(pending[0].Id), CancellationToken.None);
        ReviewPetitionResult rejectResult = await new RejectPetitionCommandHandler(_petitions, mariaSession)
            .Handle(new RejectPetitionCommand(pending[1].Id), CancellationToken.None);

        Assert.IsType<ReviewPetitionResult.Success>(acceptResult);
        Assert.IsType<ReviewPetitionResult.Success>(rejectResult);

        Petition first = Assert.IsType<Petition>(_petitions.FindById(pending[0].Id));
        Petition second = Assert.IsType<Petition>(_petitions.FindById(pending[1].Id));
        Assert.Equal(PetitionStatus.Accepted, first.Status);
        Assert.Equal(_maria, first.Reviewer);
        Assert.Equal(PetitionStatus.Rejected, second.Status);
        Assert.Equal(_maria, second.Reviewer);
    }

    [Fact(DisplayName = "Сценарий 5. Повторное рассмотрение")]
    public async Task RepeatedReviewTest()
    {
        CurrentPilotManager ivanSession = await LoginAsync("ivan", "1234");
        Petition first = await OpenPetitionAsync(ivanSession, "Выделить Venture");
        Petition second = await OpenPetitionAsync(ivanSession, "Закрыть доступ на швартовку для Blood Rider Pirates");

        CurrentPilotManager mariaSession = await LoginAsync("maria", "4321");
        var acceptHandler = new AcceptPetitionCommandHandler(_petitions, mariaSession);
        await acceptHandler.Handle(new AcceptPetitionCommand(first.Id), CancellationToken.None);
        await new RejectPetitionCommandHandler(_petitions, mariaSession)
            .Handle(new RejectPetitionCommand(second.Id), CancellationToken.None);

        ReviewPetitionResult alreadyReviewed = await acceptHandler
            .Handle(new AcceptPetitionCommand(first.Id), CancellationToken.None);
        ReviewPetitionResult notFound = await acceptHandler
            .Handle(new AcceptPetitionCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.IsType<ReviewPetitionResult.AlreadyReviewed>(alreadyReviewed);
        Assert.IsType<ReviewPetitionResult.NotFound>(notFound);

        Petition storedFirst = Assert.IsType<Petition>(_petitions.FindById(first.Id));
        Petition storedSecond = Assert.IsType<Petition>(_petitions.FindById(second.Id));
        Assert.Equal(PetitionStatus.Accepted, storedFirst.Status);
        Assert.Equal(_maria, storedFirst.Reviewer);
        Assert.Equal(PetitionStatus.Rejected, storedSecond.Status);
        Assert.Equal(_maria, storedSecond.Reviewer);
    }

    [Fact(DisplayName = "Сценарий 6. Автор определяется сессией")]
    public async Task AuthorDeterminedBySessionTest()
    {
        CurrentPilotManager ivanSession = await LoginAsync("ivan", "1234");
        await OpenPetitionAsync(ivanSession, "Выделить Venture");
        await OpenPetitionAsync(ivanSession, "Закрыть доступ на швартовку для Blood Rider Pirates");
        await new OpenPetitionCommandHandler(_petitions, ivanSession)
            .Handle(new OpenPetitionCommand("   "), CancellationToken.None);

        CurrentPilotManager mariaSession = await LoginAsync("maria", "4321");
        Petition created = await OpenPetitionAsync(mariaSession, "Доступ к Jita Forge");

        Assert.Equal(_maria, created.Author);
        Petition stored = Assert.IsType<Petition>(_petitions.FindById(created.Id));
        Assert.Equal(_maria, stored.Author);
    }

    [Fact(DisplayName = "Сценарий 7. Сводка")]
    public async Task SummaryTest()
    {
        CurrentPilotManager ivanSession = await LoginAsync("ivan", "1234");
        Petition first = await OpenPetitionAsync(ivanSession, "Выделить Venture");
        Petition second = await OpenPetitionAsync(ivanSession, "Закрыть доступ на швартовку для Blood Rider Pirates");

        CurrentPilotManager mariaSession = await LoginAsync("maria", "4321");
        await new AcceptPetitionCommandHandler(_petitions, mariaSession)
            .Handle(new AcceptPetitionCommand(first.Id), CancellationToken.None);
        await new RejectPetitionCommandHandler(_petitions, mariaSession)
            .Handle(new RejectPetitionCommand(second.Id), CancellationToken.None);

        CurrentPilotManager borisSession = await LoginAsync("boris", "5678");
        await OpenPetitionAsync(borisSession, "Записать в ночную смену");

        Summary summary = await new GetSummaryQueryHandler(_petitions)
            .Handle(new GetSummaryQuery(), CancellationToken.None);

        Assert.Equal(new Summary(3, 1, 1, 1), summary);
    }

    [Fact(DisplayName = "Валидация доменных моделей")]
    public void InvalidDomainArgumentsTest()
    {
        Assert.Throws<ArgumentException>(() => new Pilot(Guid.NewGuid(), "Иван", " ", "1234"));
        Assert.Throws<ArgumentException>(() => new Pilot(Guid.NewGuid(), "Иван", "ivan", " "));
        Assert.Throws<ArgumentException>(() => new Petition(Guid.NewGuid(), _ivan, " "));
    }

    [Fact(DisplayName = "Рассмотрение без открытой сессии")]
    public async Task ReviewWithoutSessionTest()
    {
        CurrentPilotManager ivanSession = await LoginAsync("ivan", "1234");
        Petition petition = await OpenPetitionAsync(ivanSession, "Выделить Venture");
        var emptySession = new CurrentPilotManager();

        ReviewPetitionResult acceptResult = await new AcceptPetitionCommandHandler(_petitions, emptySession)
            .Handle(new AcceptPetitionCommand(petition.Id), CancellationToken.None);
        ReviewPetitionResult rejectResult = await new RejectPetitionCommandHandler(_petitions, emptySession)
            .Handle(new RejectPetitionCommand(petition.Id), CancellationToken.None);

        Assert.IsType<ReviewPetitionResult.SessionNotOpened>(acceptResult);
        Assert.IsType<ReviewPetitionResult.SessionNotOpened>(rejectResult);
        Petition stored = Assert.IsType<Petition>(_petitions.FindById(petition.Id));
        Assert.Equal(PetitionStatus.Pending, stored.Status);
        Assert.Null(stored.Reviewer);
    }

    [Fact(DisplayName = "Повторное отклонение и несуществующая петиция")]
    public async Task RejectAlreadyReviewedAndNotFoundTest()
    {
        CurrentPilotManager ivanSession = await LoginAsync("ivan", "1234");
        Petition petition = await OpenPetitionAsync(ivanSession, "Выделить Venture");

        CurrentPilotManager mariaSession = await LoginAsync("maria", "4321");
        var rejectHandler = new RejectPetitionCommandHandler(_petitions, mariaSession);
        await rejectHandler.Handle(new RejectPetitionCommand(petition.Id), CancellationToken.None);

        ReviewPetitionResult alreadyReviewed = await rejectHandler
            .Handle(new RejectPetitionCommand(petition.Id), CancellationToken.None);
        ReviewPetitionResult notFound = await rejectHandler
            .Handle(new RejectPetitionCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.IsType<ReviewPetitionResult.AlreadyReviewed>(alreadyReviewed);
        Assert.IsType<ReviewPetitionResult.NotFound>(notFound);
        Petition stored = Assert.IsType<Petition>(_petitions.FindById(petition.Id));
        Assert.Equal(PetitionStatus.Rejected, stored.Status);
        Assert.Equal(_maria, stored.Reviewer);
    }

    [Fact(DisplayName = "Собственный приказ review нельзя")]
    public async Task CannotReviewOwnPetition()
    {
        CurrentPilotManager ivanSession = await LoginAsync("ivan", "1234");
        Petition petition = await OpenPetitionAsync(ivanSession, "ПЕтиция");
        ReviewPetitionResult accepted = await new AcceptPetitionCommandHandler(_petitions, ivanSession).Handle(new AcceptPetitionCommand(petition.Id), CancellationToken.None);
        ReviewPetitionResult reject =
            await new RejectPetitionCommandHandler(_petitions, ivanSession).Handle(
                new RejectPetitionCommand(petition.Id),
                CancellationToken.None);

        Assert.IsType<ReviewPetitionResult.OwnPetition>(accepted);
        Assert.IsType<ReviewPetitionResult.OwnPetition>(reject);

        Petition stored = Assert.IsType<Petition>(_petitions.FindById(petition.Id));
        Assert.Equal(PetitionStatus.Pending, stored.Status);
        Assert.Null(stored.Reviewer);
    }

    [Fact(DisplayName = "тестовый сценарий д14")]
    public async Task GetPendingPetitionsWithoutSession()
    {
        var first = new Petition(Guid.NewGuid(), _ivan, "Первая");
        var second = new Petition(Guid.NewGuid(), _maria, "Вторая");
        var accepted = new Petition(Guid.NewGuid(), _ivan, "Принятая");
        var rejected = new Petition(Guid.NewGuid(), _ivan, "Отклонённая");

        _petitions.Add(first);
        _petitions.Add(second);
        _petitions.Add(accepted.TryReview(_maria, accept: true)!);
        _petitions.Add(rejected.TryReview(_maria, accept: false)!);

        IReadOnlyList<PendingPetition> result = await new GetPendingPetitionsQueryHandler(_petitions)
            .Handle(new GetPendingPetitionsQuery(), CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Contains(new PendingPetition(first.Id, _ivan.CallSign, first.Topic), result);
        Assert.Contains(new PendingPetition(second.Id, _maria.CallSign, second.Topic), result);
    }

    [Fact(DisplayName = "Пустое хранилище")]
    public async Task GetPendingPetitionsFromEmptyStorage()
    {
        IReadOnlyList<PendingPetition> result = await new GetPendingPetitionsQueryHandler(_petitions)
            .Handle(new GetPendingPetitionsQuery(), CancellationToken.None);

        Assert.Empty(result);
    }

    private async Task<CurrentPilotManager> LoginAsync(string login, string password)
    {
        var session = new CurrentPilotManager();
        LoginResult result = await new LoginCommandHandler(_pilots, session)
            .Handle(new LoginCommand(login, password), CancellationToken.None);
        Assert.IsType<LoginResult.Success>(result);
        return session;
    }

    private async Task<Petition> OpenPetitionAsync(CurrentPilotManager session, string topic)
    {
        OpenPetitionResult result = await new OpenPetitionCommandHandler(_petitions, session)
            .Handle(new OpenPetitionCommand(topic), CancellationToken.None);
        return Assert.IsType<OpenPetitionResult.Success>(result).Petition;
    }

    private sealed class MockPilotRepository(params Pilot[] pilots) : IPilotRepository
    {
        public Pilot? FindByCredentials(string login, string password)
        {
            return pilots.FirstOrDefault(pilot => pilot.Login == login && pilot.Password == password);
        }
    }

    private sealed class MockPetitionRepository : IPetitionRepository
    {
        private readonly Dictionary<Guid, Petition> _petitions = [];

        public void Add(Petition petition)
        {
            _petitions.Add(petition.Id, petition);
        }

        public Petition? FindById(Guid petitionId)
        {
            return _petitions.GetValueOrDefault(petitionId);
        }

        public void Update(Petition petition)
        {
            _petitions[petition.Id] = petition;
        }

        public IReadOnlyList<Petition> GetPending()
        {
            return _petitions.Values.Where(petition => petition.Status == PetitionStatus.Pending).ToArray();
        }

        public IReadOnlyList<Petition> GetAll()
        {
            return _petitions.Values.ToArray();
        }
    }
}

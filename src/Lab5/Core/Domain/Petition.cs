namespace Core.Domain;

public sealed class Petition
{
    public Petition(Guid id, Pilot author, string topic)
        : this(id, author, topic, PetitionStatus.Pending, null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(topic);
    }

    private Petition(Guid id, Pilot author, string topic, PetitionStatus status, Pilot? reviewer)
    {
        Id = id;
        Author = author;
        Topic = topic;
        Status = status;
        Reviewer = reviewer;
    }

    public Guid Id { get; }

    public Pilot Author { get; }

    public string Topic { get; }

    public PetitionStatus Status { get; }

    public Pilot? Reviewer { get; }

    public Petition? TryReview(Pilot reviewer, bool accept)
    {
        if (Status != PetitionStatus.Pending)
            return null;

        PetitionStatus status = accept ? PetitionStatus.Accepted : PetitionStatus.Rejected;
        return new Petition(Id, Author, Topic, status, reviewer);
    }
}

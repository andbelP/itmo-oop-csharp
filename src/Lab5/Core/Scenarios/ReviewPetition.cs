using Core.Domain;
using Core.Repositories;

namespace Core.Scenarios;

internal static class ReviewPetition
{
    public static ReviewPetitionResult Handle(
        IPetitionRepository petitions,
        Guid petitionId,
        Pilot? reviewer,
        bool accept)
    {
        if (reviewer is null)
            return new ReviewPetitionResult.SessionNotOpened();

        Petition? petition = petitions.FindById(petitionId);
        if (petition is null)
            return new ReviewPetitionResult.NotFound();

        Petition? reviewed = petition.TryReview(reviewer, accept);
        if (reviewed is null)
            return new ReviewPetitionResult.AlreadyReviewed();

        petitions.Update(reviewed);
        return new ReviewPetitionResult.Success();
    }
}

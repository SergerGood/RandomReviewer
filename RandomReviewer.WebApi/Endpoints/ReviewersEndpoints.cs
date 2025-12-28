namespace RandomReviewer.WebApi.Endpoints;

public static class ReviewersEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/reviewers", (IReviewerRepository reviewerRepository) =>
            reviewerRepository.GetAll());

        app.MapGet("/reviewers/active-primary", (IReviewerRepository reviewerRepository) =>
            reviewerRepository.GetActivePrimaryReviewers());

        app.MapGet("/reviewers/active-secondary", (IReviewerRepository reviewerRepository) =>
            reviewerRepository.GetActiveSecondaryReviewers());

        app.MapGet("/reviewers/absent", (IReviewerRepository reviewerRepository) =>
            reviewerRepository.GetAbsentReviewers());

        app.MapPut("/reviewers/{id:int}", async (int id, bool isAbsent,
            IReviewerRepository reviewerRepository,
            IRandomizer randomizer,
            CancellationToken ct) =>
        {
            var reviewer = await reviewerRepository.GetById(id, ct);
            if (reviewer is null)
            {
                return Results.NotFound();
            }

            var updatedReviewer = await reviewerRepository.UpdateAbsent(reviewer.Id, isAbsent, ct);
            await randomizer.Reset();

            return Results.Ok(updatedReviewer);
        });
    }
}
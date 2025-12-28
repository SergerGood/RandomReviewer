namespace RandomReviewer.WebApi.Endpoints;

public static class ReviewersHistoryEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/reviewers-history", async (int? pageIndex, int? pageSize, IReviewerHistoryRepository repository) =>
        {
            var result = await repository.GetHistory(pageIndex ?? 0, pageSize ?? 10);

            return new PaginatedResult<ReviewersHistoryResponse>(
                result.PageIndex,
                result.PageSize,
                result.Count,
                result.Data.Select(x => new ReviewersHistoryResponse(x.Reviewer.Name, x.CreatedAt))
            );
        });

        app.MapGet("/reviewers-history/count", async (bool isPrimary, int daysWindow, IReviewerHistoryRepository repository) =>
        {
            var countWindow = TimeSpan.FromDays(daysWindow);
            var since = DateTime.UtcNow - countWindow;

            var result = await repository.GetActiveReviewersWithCount(isPrimary, since);
            return result.Select(x => new ReviewersCountResponse(x.Reviewer.Name, x.Count));
        });
    }
}

public record ReviewersHistoryResponse(string Name, DateTime CreatedAt);

public record ReviewersCountResponse(string Name, int Count);
namespace RandomReviewer.WebApi.Endpoints;

public static class RandomEndpoints
{
    public static void Map(WebApplication app) =>
        app.MapGet("/random/next", async (int? skipReviewerId, int daysWindow, IRandomizer randomizer, CancellationToken ct) =>
        {
            var result = await randomizer.Next(skipReviewerId, daysWindow, ct);
            return new RandomReviewersResponse(result.PrimaryName, result.SecondaryName);
        });
}

public record RandomReviewersResponse(string PrimaryName, string SecondaryName);
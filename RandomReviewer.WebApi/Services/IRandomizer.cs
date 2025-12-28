namespace RandomReviewer.WebApi.Services;

public interface IRandomizer
{
    Task Reset();
    Task<(string PrimaryName, string SecondaryName)> Next(int? skipReviewerId, int daysWindow, CancellationToken ct);
}
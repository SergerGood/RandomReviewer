namespace RandomReviewer.WebApi.Services;

public class Randomizer(IReviewerHistoryRepository reviewerHistoryRepository, IReviewerRepository reviewerRepository)
    : IRandomizer
{
    private Queue<int> _primaryQueue = new();
    private Queue<int> _secondaryQueue = new();

    private DateTime _since;

    public async Task Reset()
    {
        if (_since == default)
        {
            _since = DateTime.UtcNow - TimeSpan.FromDays(10);
        }

        await RefillPrimary(_since);
        await RefillPrimary(_since);
    }

    public async Task<(string PrimaryName, string SecondaryName)> Next(int? skipReviewerId, int daysWindow, CancellationToken ct)
    {
        var countWindow = TimeSpan.FromDays(daysWindow);
        _since = DateTime.UtcNow - countWindow;

        var primary = await GetPrimaryReviewer(skipReviewerId, _since, ct);
        var secondary = await GetSecondaryReviewer(skipReviewerId, _since, ct);

        return (primary!.Name, secondary!.Name);
    }

    private async Task<Reviewer?> GetPrimaryReviewer(int? skipId, DateTime since, CancellationToken ct)
    {
        if (_primaryQueue.Count == 0)
        {
            await RefillPrimary(since);
        }

        if (!TryGetNextReviewerId(_primaryQueue, skipId, out var primaryId))
        {
            await RefillPrimary(since);
        }

        return await UpdateHistoryAndGetReviewer(primaryId, ct);
    }

    private async Task<Reviewer?> GetSecondaryReviewer(int? skipId, DateTime since, CancellationToken ct)
    {
        if (_secondaryQueue.Count == 0)
        {
            await RefillSecondary(since);
        }

        if (!TryGetNextReviewerId(_secondaryQueue, skipId, out var secondaryId))
        {
            await RefillSecondary(since);
        }

        return await UpdateHistoryAndGetReviewer(secondaryId, ct);
    }

    private static bool TryGetNextReviewerId(Queue<int> reviewersQueue, int? skipId, out int reviewerId)
    {
        reviewerId = 0;
        var nextReviewerId = reviewersQueue.Dequeue();

        if (skipId != nextReviewerId)
        {
            reviewerId = nextReviewerId;
            return true;
        }

        if (reviewersQueue.Count == 0)
        {
            return false;
        }

        var anotherNextReviewerId = reviewersQueue.Dequeue();
        reviewersQueue.Enqueue(nextReviewerId);

        reviewerId = anotherNextReviewerId;
        return true;
    }

    private async Task<Reviewer?> UpdateHistoryAndGetReviewer(int reviewerId, CancellationToken ct)
    {
        await reviewerHistoryRepository.AddHistory(reviewerId);
        return await reviewerRepository.GetById(reviewerId, ct);
    }

    private async Task RefillPrimary(DateTime since) =>
        _primaryQueue = new Queue<int>(await BuildOrderedQueueIdsAsync(true, since));

    private async Task RefillSecondary(DateTime since) =>
        _secondaryQueue = new Queue<int>(await BuildOrderedQueueIdsAsync(false, since));

    private async Task<int[]> BuildOrderedQueueIdsAsync(bool isPrimary, DateTime since)
    {
        var counts = await reviewerHistoryRepository.GetActiveReviewersWithCount(isPrimary, since);

        var ordered = counts
            .GroupBy(x => x.Count)
            .OrderBy(g => g.Key)
            .SelectMany(g =>
            {
                var ids = g.Select(x => x.Reviewer.Id).ToArray();
                Shuffle(ids);
                return ids;
            })
            .ToArray();

        return ordered;
    }

    private static void Shuffle(int[] arr)
    {
        for (var i = arr.Length - 1; i > 0; i--)
        {
            var j = Random.Shared.Next(i + 1);
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }
    }
}
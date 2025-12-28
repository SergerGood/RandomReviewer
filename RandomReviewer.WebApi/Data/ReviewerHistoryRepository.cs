namespace RandomReviewer.WebApi.Data;

public class ReviewerHistoryRepository(AppDbContext dbContext) : IReviewerHistoryRepository
{
    public async Task AddHistory(int reviewerId)
    {
        var history = new ReviewerHistory
        {
            ReviewerId = reviewerId,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.ReviewersHistory.Add(history);
        await dbContext.SaveChangesAsync();
    }

    public async Task<List<(Reviewer Reviewer, int Count)>> GetActiveReviewersWithCount(bool isPrimary, DateTime? since)
    {
        var reviewers = await dbContext.Reviewers
            .Where(r => !r.IsAbsent && r.IsPrimary == isPrimary)
            .Select(r => new
            {
                Reviewer = r,
                Count = dbContext.ReviewersHistory.Count(h => h.ReviewerId == r.Id
                    && (since == null || h.CreatedAt >= since))
            })
            .AsNoTracking()
            .ToListAsync();

        return reviewers.Select(x => (x.Reviewer, x.Count)).ToList();
    }

    public async Task<PaginatedResult<ReviewerHistory>> GetHistory(int pageIndex, int pageSize)
    {
        var totalCount = await dbContext.ReviewersHistory.CountAsync();

        var history = await dbContext.ReviewersHistory
            .Include(x => x.Reviewer)
            .OrderByDescending(x => x.CreatedAt)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync();

        return new PaginatedResult<ReviewerHistory>(pageIndex, pageSize, totalCount, history);
    }
}
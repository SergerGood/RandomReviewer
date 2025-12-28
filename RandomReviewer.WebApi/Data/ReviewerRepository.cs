namespace RandomReviewer.WebApi.Data;

public class ReviewerRepository(AppDbContext dbContext) : IReviewerRepository
{
    public IAsyncEnumerable<Reviewer> GetActivePrimaryReviewers() => dbContext.Reviewers
        .Where(x => x.IsPrimary && !x.IsAbsent)
        .AsNoTracking()
        .AsAsyncEnumerable();

    public IAsyncEnumerable<Reviewer> GetActiveSecondaryReviewers() => dbContext.Reviewers
        .Where(x => !x.IsPrimary && !x.IsAbsent)
        .AsNoTracking()
        .AsAsyncEnumerable();

    public IAsyncEnumerable<Reviewer> GetAbsentReviewers() => dbContext.Reviewers
        .Where(x => x.IsAbsent)
        .AsNoTracking()
        .AsAsyncEnumerable();

    public IAsyncEnumerable<Reviewer> GetAll() => dbContext.Reviewers
        .AsNoTracking()
        .AsAsyncEnumerable();

    public async Task<Reviewer?> GetById(int id, CancellationToken ct) => await dbContext.Reviewers
        .SingleOrDefaultAsync(x => x.Id == id, ct);

    public async Task<Reviewer> UpdateAbsent(int id, bool isAbsent, CancellationToken ct)
    {
        var reviewer = await dbContext.Reviewers.FindAsync(new object?[] { id }, ct);
        if (reviewer is null)
        {
            throw new InvalidOperationException($"reviewer {id} not found");
        }

        reviewer.IsAbsent = isAbsent;

        await dbContext.SaveChangesAsync(ct);

        return reviewer;
    }
}
namespace RandomReviewer.WebApi.Data;

public interface IReviewerRepository
{
    IAsyncEnumerable<Reviewer> GetActivePrimaryReviewers();
    IAsyncEnumerable<Reviewer> GetActiveSecondaryReviewers();
    IAsyncEnumerable<Reviewer> GetAbsentReviewers();
    IAsyncEnumerable<Reviewer> GetAll();
    Task<Reviewer?> GetById(int id, CancellationToken ct);
    Task<Reviewer> UpdateAbsent(int id, bool isAbsent, CancellationToken ct);
}
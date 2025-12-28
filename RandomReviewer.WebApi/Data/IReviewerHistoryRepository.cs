namespace RandomReviewer.WebApi.Data;

public interface IReviewerHistoryRepository
{
    Task AddHistory(int reviewerId);
    Task<PaginatedResult<ReviewerHistory>> GetHistory(int pageIndex, int pageSize);
    Task<List<(Reviewer Reviewer, int Count)>> GetActiveReviewersWithCount(bool isPrimary, DateTime? since);
}
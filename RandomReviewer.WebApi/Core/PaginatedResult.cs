namespace RandomReviewer.WebApi.Core;

public record PaginatedResult<T>(int PageIndex, int PageSize, int Count, IEnumerable<T> Data);
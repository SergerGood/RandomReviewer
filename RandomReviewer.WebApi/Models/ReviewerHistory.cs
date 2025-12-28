namespace RandomReviewer.WebApi.Models;

public class ReviewerHistory
{
    public int Id { get; set; }
    public int ReviewerId { get; set; }
    public Reviewer Reviewer { get; set; }
    public DateTime CreatedAt { get; set; }
}
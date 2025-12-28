namespace RandomReviewer.WebApi.Models;

public class Reviewer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsPrimary { get; set; }
    public bool IsAbsent { get; set; }

    public override string ToString() => Name;
}
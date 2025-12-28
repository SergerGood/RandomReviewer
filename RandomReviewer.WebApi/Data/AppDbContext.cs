namespace RandomReviewer.WebApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Reviewer> Reviewers { get; set; } = null!;
    public DbSet<ReviewerHistory> ReviewersHistory { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Reviewer>().HasData(
            new Reviewer { Id = 1, Name = "Michael Joseph Jackson", IsPrimary = true, IsAbsent = false },
            new Reviewer { Id = 2, Name = "АDonald John Trump", IsPrimary = false, IsAbsent = false }
        );
}
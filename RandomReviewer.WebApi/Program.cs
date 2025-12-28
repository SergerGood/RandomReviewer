var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services
    .AddSqlite<AppDbContext>(connectionString)
    .AddScoped<IReviewerRepository, ReviewerRepository>()
    .AddScoped<IReviewerHistoryRepository, ReviewerHistoryRepository>()
    .AddSingleton<IRandomizer, Randomizer>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseSwagger();
app.UseSwaggerUI();

ReviewersEndpoints.Map(app);
ReviewersHistoryEndpoints.Map(app);
RandomEndpoints.Map(app);

app.Run();
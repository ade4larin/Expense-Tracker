using Microsoft.EntityFrameworkCore;

public static class DatabaseExtensions
{
    public static IServiceCollection AddPostgresDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'Default' is missing. Configure it with user-secrets or the ConnectionStrings__Default environment variable.");
        }

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }

    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        if (app.Environment.IsEnvironment("Testing"))
        {
            return;
        }

        var runMigrations = app.Environment.IsDevelopment() ||
            string.Equals(app.Configuration["RUN_MIGRATIONS"], "true", StringComparison.OrdinalIgnoreCase);
        if (!runMigrations)
        {
            return;
        }

        var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
        var logger = loggerFactory.CreateLogger(nameof(DatabaseExtensions));
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        logger.LogInformation("Applying migrations");
        try
        {
            await db.Database.MigrateAsync();
            logger.LogInformation("Migrations applied");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to apply migrations");
            throw;
        }
    }
}

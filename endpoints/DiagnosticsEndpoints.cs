using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Endpoints;

public static class DiagnosticsEndpoints
{
    public static void MapDiagnosticsEndpoints(this WebApplication app)
    {
        app.MapGet("/diag/db", async (AppDbContext db) =>
        {
            try
            {
                var canConnect = await db.Database.CanConnectAsync();
                var applied = await db.Database.GetAppliedMigrationsAsync();
                var pending = await db.Database.GetPendingMigrationsAsync();
                var cs = db.Database.GetConnectionString() ?? "";
                var host = cs.Split(';').FirstOrDefault(p => p.StartsWith("Host=", StringComparison.OrdinalIgnoreCase));

                return Results.Ok(new { canConnect, host, applied, pending });
            }
            catch (Exception ex)
            {
                return Results.Text(ex.ToString(), "text/plain", statusCode: 500);
            }
        });
    }
}
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExpenseTrackerOpenApi();

if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddPostgresDatabase(builder.Configuration);
}

var app = builder.Build();
await app.ApplyDevelopmentMigrationsAsync();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionFeature = context.Features.Get<IExceptionHandlerFeature>();
        var exception = exceptionFeature?.Error;
        var detail = app.Environment.IsDevelopment()
            ? exception?.Message ?? "An unexpected error occurred."
            : "An unexpected error occurred.";

        await Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "An unexpected error occurred.",
            detail: detail).ExecuteAsync(context);
    });
});

if (app.Environment.IsDevelopment())
{
    app.MapExpenseTrackerOpenApi();
}

app.UseHttpsRedirection();

app.MapTransactionEndpoints();
app.MapCategoryEndpoints();
app.MapBudgetEndpoints();
app.MapSavingsGoalEndpoints();
app.MapAccountEndpoints();
app.MapDiagnosticsEndpoints();

app.Run();

public partial class Program { }


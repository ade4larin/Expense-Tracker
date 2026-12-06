using Microsoft.OpenApi;

public static class OpenApiExtensions
{
    public static IServiceCollection AddExpenseTrackerOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi("v1", options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info = new OpenApiInfo
                {
                    Title = "Expense Tracker API",
                    Version = "v1",
                    Description = "An API for manually tracking personal accounts, transactions, budgets, and savings goals."
                };

                return Task.CompletedTask;
            });
        });

        return services;
    }

    public static WebApplication MapExpenseTrackerOpenApi(this WebApplication app)
    {
        app.MapOpenApi("/openapi/{documentName}.json");
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "Expense Tracker API v1");
        });

        return app;
    }
}

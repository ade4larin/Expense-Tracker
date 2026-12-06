using Microsoft.EntityFrameworkCore;

static class BudgetEndpoints
{
    public static void MapBudgetEndpoints(this WebApplication app)
    {
        app.MapPost("/budgets", async (Budget budget, AppDbContext db) =>
        {
            if (budget.Limit <= 0)
            {
                return ApiResponses.Validation(nameof(budget.Limit), "Budget limit must be greater than 0.");
            }

            if (!await db.Categories.AnyAsync(c => c.Id == budget.CategoryId))
            {
                return ApiResponses.Validation(nameof(budget.CategoryId), "Category does not exist.");
            }

            db.Budgets.Add(budget);
            await db.SaveChangesAsync();
            return Results.Created($"/budgets/{budget.Id}", budget);
        })
        .WithTags("Budgets")
        .WithSummary("Create a budget")
        .WithDescription("Creates a positive spending limit for an existing category and date.")
        .Produces<Budget>(StatusCodes.Status201Created)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapGet("/budgets", async (AppDbContext db) =>
            Results.Ok(await db.Budgets.ToListAsync()))
        .WithTags("Budgets")
        .WithSummary("List budgets")
        .WithDescription("Returns all budgets.")
        .Produces<List<Budget>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapGet("/budgets/{id}", async (int id, AppDbContext db) =>
        {
            var budget = await db.Budgets.FindAsync(id);
            return budget is null ? ApiResponses.NotFound("Budget not found.") : Results.Ok(budget);
        })
        .WithTags("Budgets")
        .WithSummary("Get a budget")
        .WithDescription("Returns the budget with the specified ID.")
        .Produces<Budget>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapGet("/budgets/{id}/status", async (int id, AppDbContext db) =>
        {
            var budget = await db.Budgets.FindAsync(id);
            if (budget is null)
            {
                return ApiResponses.NotFound("Budget not found.");
            }

            var totalSpent = await db.Transactions
                .Where(t => t.CategoryId == budget.CategoryId &&
                    t.Date.Year == budget.Time.Year &&
                    t.Date.Month == budget.Time.Month)
                .SumAsync(t => t.Amount);

            return Results.Ok(new BudgetStatusResponse(
                budget.Id,
                budget.CategoryId,
                budget.Limit,
                budget.Time,
                totalSpent,
                budget.Limit - totalSpent));
        })
        .WithTags("Budgets")
        .WithSummary("Get budget status")
        .WithDescription("Calculates transaction spending and remaining budget for the same category and calendar month.")
        .Produces<BudgetStatusResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapPatch("/budgets/{id}", async (int id, Budget updatedBudget, AppDbContext db) =>
        {
            var budget = await db.Budgets.FindAsync(id);
            if (budget is null)
            {
                return ApiResponses.NotFound("Budget not found.");
            }

            if (updatedBudget.Limit <= 0)
            {
                return ApiResponses.Validation(nameof(updatedBudget.Limit), "Budget limit must be greater than 0.");
            }

            if (!await db.Categories.AnyAsync(c => c.Id == updatedBudget.CategoryId))
            {
                return ApiResponses.Validation(nameof(updatedBudget.CategoryId), "Category does not exist.");
            }

            budget.CategoryId = updatedBudget.CategoryId;
            budget.Limit = updatedBudget.Limit;
            budget.Time = updatedBudget.Time;
            await db.SaveChangesAsync();
            return Results.Ok(budget);
        })
        .WithTags("Budgets")
        .WithSummary("Update a budget")
        .WithDescription("Replaces a budget's category, positive limit, and date.")
        .Produces<Budget>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapDelete("/budgets/{id}", async (int id, AppDbContext db) =>
        {
            var budget = await db.Budgets.FindAsync(id);
            if (budget is null)
            {
                return ApiResponses.NotFound("Budget not found.");
            }

            db.Budgets.Remove(budget);
            await db.SaveChangesAsync();
            return Results.Ok(new ApiMessage("Budget deleted successfully."));
        })
        .WithTags("Budgets")
        .WithSummary("Delete a budget")
        .WithDescription("Deletes the budget with the specified ID.")
        .Produces<ApiMessage>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);
    }
}

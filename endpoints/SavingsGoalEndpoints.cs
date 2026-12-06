using Microsoft.EntityFrameworkCore;

static class SavingsGoalEndpoints
{
    public static void MapSavingsGoalEndpoints(this WebApplication app)
    {
        app.MapPost("/savings-goals", async (SavingsGoal savingsGoal, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(savingsGoal.Name))
            {
                return ApiResponses.Validation(nameof(savingsGoal.Name), "Savings goal name cannot be empty.");
            }

            if (savingsGoal.Target <= 0)
            {
                return ApiResponses.Validation(nameof(savingsGoal.Target), "Savings goal target must be greater than 0.");
            }

            if (savingsGoal.Deadline <= DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return ApiResponses.Validation(nameof(savingsGoal.Deadline), "Savings goal deadline must be in the future.");
            }

            if (!await db.Categories.AnyAsync(c => c.Id == savingsGoal.CategoryId))
            {
                return ApiResponses.Validation(nameof(savingsGoal.CategoryId), "Category does not exist.");
            }

            savingsGoal.Name = savingsGoal.Name.Trim();
            db.SavingsGoals.Add(savingsGoal);
            await db.SaveChangesAsync();
            return Results.Created($"/savings-goals/{savingsGoal.Id}", savingsGoal);
        })
        .WithTags("Savings Goals")
        .WithSummary("Create a savings goal")
        .WithDescription("Creates a named goal with a positive target, future deadline, and existing category.")
        .Produces<SavingsGoal>(StatusCodes.Status201Created)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapGet("/savings-goals", async (AppDbContext db) =>
            Results.Ok(await db.SavingsGoals.ToListAsync()))
        .WithTags("Savings Goals")
        .WithSummary("List savings goals")
        .WithDescription("Returns all savings goals.")
        .Produces<List<SavingsGoal>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapGet("/savings-goals/{id}", async (int id, AppDbContext db) =>
        {
            var savingsGoal = await db.SavingsGoals.FindAsync(id);
            if (savingsGoal is null)
            {
                return ApiResponses.NotFound("Savings goal not found.");
            }

            var current = await db.Transactions
                .Where(t => t.CategoryId == savingsGoal.CategoryId)
                .SumAsync(t => t.Amount);

            return Results.Ok(new SavingsGoalProgressResponse(
                savingsGoal.Id,
                savingsGoal.Name,
                savingsGoal.Target,
                savingsGoal.Deadline,
                current,
                savingsGoal.Target - current));
        })
        .WithTags("Savings Goals")
        .WithSummary("Get savings goal progress")
        .WithDescription("Returns the goal and its current transaction total and remaining target for the associated category.")
        .Produces<SavingsGoalProgressResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapPatch("/savings-goals/{id}", async (int id, SavingsGoal updatedSavingsGoal, AppDbContext db) =>
        {
            var savingsGoal = await db.SavingsGoals.FindAsync(id);
            if (savingsGoal is null)
            {
                return ApiResponses.NotFound("Savings goal not found.");
            }

            if (string.IsNullOrWhiteSpace(updatedSavingsGoal.Name))
            {
                return ApiResponses.Validation(nameof(updatedSavingsGoal.Name), "Savings goal name cannot be empty.");
            }

            if (updatedSavingsGoal.Target <= 0)
            {
                return ApiResponses.Validation(nameof(updatedSavingsGoal.Target), "Savings goal target must be greater than 0.");
            }

            if (updatedSavingsGoal.Deadline <= DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return ApiResponses.Validation(nameof(updatedSavingsGoal.Deadline), "Savings goal deadline must be in the future.");
            }

            if (!await db.Categories.AnyAsync(c => c.Id == updatedSavingsGoal.CategoryId))
            {
                return ApiResponses.Validation(nameof(updatedSavingsGoal.CategoryId), "Category does not exist.");
            }

            savingsGoal.Name = updatedSavingsGoal.Name.Trim();
            savingsGoal.Target = updatedSavingsGoal.Target;
            savingsGoal.Deadline = updatedSavingsGoal.Deadline;
            savingsGoal.CategoryId = updatedSavingsGoal.CategoryId;
            await db.SaveChangesAsync();
            return Results.Ok(savingsGoal);
        })
        .WithTags("Savings Goals")
        .WithSummary("Update a savings goal")
        .WithDescription("Updates the name, positive target, future deadline, and category of a goal.")
        .Produces<SavingsGoal>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapDelete("/savings-goals/{id}", async (int id, AppDbContext db) =>
        {
            var savingsGoal = await db.SavingsGoals.FindAsync(id);
            if (savingsGoal is null)
            {
                return ApiResponses.NotFound("Savings goal not found.");
            }

            db.SavingsGoals.Remove(savingsGoal);
            await db.SaveChangesAsync();
            return Results.Ok(new ApiMessage("Savings goal deleted successfully."));
        })
        .WithTags("Savings Goals")
        .WithSummary("Delete a savings goal")
        .WithDescription("Deletes the savings goal with the specified ID.")
        .Produces<ApiMessage>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);
    }
}

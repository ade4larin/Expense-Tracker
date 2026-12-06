using Microsoft.EntityFrameworkCore;

static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        app.MapPost("/categories", async (Category category, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                return ApiResponses.Validation(nameof(category.Name), "Category name cannot be empty.");
            }

            var name = category.Name.Trim();
            if (await db.Categories.AnyAsync(c => c.Name.ToLower() == name.ToLower()))
            {
                return ApiResponses.Conflict("A category with this name already exists.");
            }

            category.Name = name;
            db.Categories.Add(category);
            await db.SaveChangesAsync();
            return Results.Created($"/categories/{category.Id}", category);
        })
        .WithTags("Categories")
        .WithSummary("Create a category")
        .WithDescription("Creates a category with a non-empty, case-insensitively unique name.")
        .Produces<Category>(StatusCodes.Status201Created)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapGet("/categories", async (AppDbContext db) =>
            Results.Ok(await db.Categories.ToListAsync()))
        .WithTags("Categories")
        .WithSummary("List categories")
        .WithDescription("Returns all categories.")
        .Produces<List<Category>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapGet("/categories/{id}", async (int id, AppDbContext db) =>
        {
            var category = await db.Categories.FindAsync(id);
            return category is null ? ApiResponses.NotFound("Category not found.") : Results.Ok(category);
        })
        .WithTags("Categories")
        .WithSummary("Get a category")
        .WithDescription("Returns the category with the specified ID.")
        .Produces<Category>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapPatch("/categories/{id}", async (int id, Category updatedCategory, AppDbContext db) =>
        {
            var category = await db.Categories.FindAsync(id);
            if (category is null)
            {
                return ApiResponses.NotFound("Category not found.");
            }

            if (string.IsNullOrWhiteSpace(updatedCategory.Name))
            {
                return ApiResponses.Validation(nameof(updatedCategory.Name), "Category name cannot be empty.");
            }

            var name = updatedCategory.Name.Trim();
            if (await db.Categories.AnyAsync(c => c.Id != id && c.Name.ToLower() == name.ToLower()))
            {
                return ApiResponses.Conflict("A category with this name already exists.");
            }

            category.Name = name;
            await db.SaveChangesAsync();
            return Results.Ok(category);
        })
        .WithTags("Categories")
        .WithSummary("Update a category")
        .WithDescription("Updates a category name, preserving case-insensitive uniqueness.")
        .Produces<Category>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapDelete("/categories/{id}", async (int id, AppDbContext db) =>
        {
            var category = await db.Categories.FindAsync(id);
            if (category is null)
            {
                return ApiResponses.NotFound("Category not found.");
            }

            var isReferenced =
                await db.Transactions.AnyAsync(t => t.CategoryId == id) ||
                await db.Budgets.AnyAsync(b => b.CategoryId == id) ||
                await db.SavingsGoals.AnyAsync(g => g.CategoryId == id);
            if (isReferenced)
            {
                return ApiResponses.Conflict("Category cannot be deleted while transactions, budgets, or savings goals reference it.");
            }

            db.Categories.Remove(category);
            await db.SaveChangesAsync();
            return Results.Ok(new ApiMessage("Category deleted successfully."));
        })
        .WithTags("Categories")
        .WithSummary("Delete a category")
        .WithDescription("Deletes a category only when no transactions, budgets, or savings goals reference it.")
        .Produces<ApiMessage>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status500InternalServerError);
    }
}

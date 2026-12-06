using Microsoft.EntityFrameworkCore;

static class AccountEndpoints
{
    public static void MapAccountEndpoints(this WebApplication app)
    {
        app.MapPost("/accounts", async (Account account, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(account.Name))
            {
                return ApiResponses.Validation(nameof(account.Name), "Account name cannot be empty.");
            }

            if (!IsValidAccountType(account.Type))
            {
                return ApiResponses.Validation(nameof(account.Type), "Account type must be Bank, Cash, or Wallet.");
            }

            account.Name = account.Name.Trim();
            account.Balance = 0;
            db.Accounts.Add(account);
            await db.SaveChangesAsync();
            return Results.Created($"/accounts/{account.Id}", account);
        })
        .WithTags("Accounts")
        .WithSummary("Create an account")
        .WithDescription("Creates an account with a zero balance. Balances are maintained from transactions.")
        .Produces<Account>(StatusCodes.Status201Created)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapGet("/accounts", async (AppDbContext db) =>
            Results.Ok(await db.Accounts.ToListAsync()))
        .WithTags("Accounts")
        .WithSummary("List accounts")
        .WithDescription("Returns all accounts.")
        .Produces<List<Account>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapGet("/accounts/{id}", async (int id, AppDbContext db) =>
        {
            var account = await db.Accounts.FindAsync(id);
            return account is null ? ApiResponses.NotFound("Account not found.") : Results.Ok(account);
        })
        .WithTags("Accounts")
        .WithSummary("Get an account")
        .WithDescription("Returns the account with the specified ID.")
        .Produces<Account>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapPatch("/accounts/{id}", async (int id, UpdateAccountRequest request, AppDbContext db) =>
        {
            var account = await db.Accounts.FindAsync(id);
            if (account is null)
            {
                return ApiResponses.NotFound("Account not found.");
            }

            if (request.Balance.HasValue)
            {
                return ApiResponses.Validation(nameof(request.Balance), "Account balance cannot be set directly.");
            }

            if (request.Name is not null && string.IsNullOrWhiteSpace(request.Name))
            {
                return ApiResponses.Validation(nameof(request.Name), "Account name cannot be empty.");
            }

            if (request.Type is not null && !IsValidAccountType(request.Type))
            {
                return ApiResponses.Validation(nameof(request.Type), "Account type must be Bank, Cash, or Wallet.");
            }

            if (request.Name is not null)
            {
                account.Name = request.Name.Trim();
            }

            if (request.Type is not null)
            {
                account.Type = request.Type;
            }

            await db.SaveChangesAsync();
            return Results.Ok(account);
        })
        .WithTags("Accounts")
        .WithSummary("Update an account")
        .WithDescription("Updates the account name and/or type. The balance is maintained by transactions and cannot be changed here.")
        .Produces<Account>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapDelete("/accounts/{id}", async (int id, AppDbContext db) =>
        {
            var account = await db.Accounts.FindAsync(id);
            if (account is null)
            {
                return ApiResponses.NotFound("Account not found.");
            }

            if (await db.Transactions.AnyAsync(t => t.AccountId == id))
            {
                return ApiResponses.Conflict("Account cannot be deleted while transactions reference it.");
            }

            db.Accounts.Remove(account);
            await db.SaveChangesAsync();
            return Results.Ok(new ApiMessage("Account deleted successfully."));
        })
        .WithTags("Accounts")
        .WithSummary("Delete an account")
        .WithDescription("Deletes an account only when no transactions reference it.")
        .Produces<ApiMessage>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status500InternalServerError);
    }

    private static bool IsValidAccountType(string type) => type is "Bank" or "Cash" or "Wallet";
}

sealed class UpdateAccountRequest
{
    public string? Name { get; init; }
    public string? Type { get; init; }
    public decimal? Balance { get; init; }
}

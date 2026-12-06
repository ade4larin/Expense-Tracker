using Microsoft.EntityFrameworkCore;

static class TransactionEndpoints
{
    public static void MapTransactionEndpoints(this WebApplication app)
    {
        app.MapPost("/transactions", async (Transaction transaction, AppDbContext db) =>
        {
            if (transaction.Amount <= 0)
            {
                return ApiResponses.Validation(nameof(transaction.Amount), "Transaction amount must be greater than 0.");
            }

            if (!await db.Categories.AnyAsync(c => c.Id == transaction.CategoryId))
            {
                return ApiResponses.Validation(nameof(transaction.CategoryId), "Category does not exist.");
            }

            if (!IsValidTransactionType(transaction.Type))
            {
                return ApiResponses.Validation(nameof(transaction.Type), "Transaction type must be Income or Expense.");
            }

            var account = await db.Accounts.FindAsync(transaction.AccountId);
            if (account is null)
            {
                return ApiResponses.Validation(nameof(transaction.AccountId), "Account does not exist.");
            }

            account.Balance += GetBalanceChange(transaction);
            db.Transactions.Add(transaction);
            await db.SaveChangesAsync();
            return Results.Created($"/transactions/{transaction.Id}", transaction);
        })
        .WithTags("Transactions")
        .WithSummary("Create a transaction")
        .WithDescription("Creates an income or expense transaction and updates the linked account balance.")
        .Produces<Transaction>(StatusCodes.Status201Created)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapGet("/transactions", async (AppDbContext db) =>
        {
            var transactions = await db.Transactions
                .Include(t => t.Category)
                .Include(t => t.Account)
                .ToListAsync();
            return Results.Ok(transactions);
        })
        .WithTags("Transactions")
        .WithSummary("List transactions")
        .WithDescription("Returns all transactions with their associated categories and accounts.")
        .Produces<List<Transaction>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapGet("/transactions/{id}", async (int id, AppDbContext db) =>
        {
            var transaction = await db.Transactions
                .Include(t => t.Category)
                .Include(t => t.Account)
                .FirstOrDefaultAsync(t => t.Id == id);
            return transaction is null ? ApiResponses.NotFound("Transaction not found.") : Results.Ok(transaction);
        })
        .WithTags("Transactions")
        .WithSummary("Get a transaction")
        .WithDescription("Returns the transaction with the specified ID, including its category and account.")
        .Produces<Transaction>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapPatch("/transactions/{id}", async (int id, Transaction updatedTransaction, AppDbContext db) =>
        {
            var transaction = await db.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (transaction is null)
            {
                return ApiResponses.NotFound("Transaction not found.");
            }

            if (updatedTransaction.Amount <= 0)
            {
                return ApiResponses.Validation(nameof(updatedTransaction.Amount), "Transaction amount must be greater than 0.");
            }

            if (!await db.Categories.AnyAsync(c => c.Id == updatedTransaction.CategoryId))
            {
                return ApiResponses.Validation(nameof(updatedTransaction.CategoryId), "Category does not exist.");
            }

            if (!IsValidTransactionType(updatedTransaction.Type))
            {
                return ApiResponses.Validation(nameof(updatedTransaction.Type), "Transaction type must be Income or Expense.");
            }

            var oldAccount = transaction.Account;
            if (oldAccount is null)
            {
                return ApiResponses.Validation(nameof(transaction.AccountId), "Transaction account does not exist.");
            }

            var newAccount = await db.Accounts.FindAsync(updatedTransaction.AccountId);
            if (newAccount is null)
            {
                return ApiResponses.Validation(nameof(updatedTransaction.AccountId), "Account does not exist.");
            }

            oldAccount.Balance -= GetBalanceChange(transaction);
            transaction.CategoryId = updatedTransaction.CategoryId;
            transaction.Amount = updatedTransaction.Amount;
            transaction.Type = updatedTransaction.Type;
            transaction.AccountId = updatedTransaction.AccountId;
            transaction.Account = newAccount;
            transaction.IsPaid = updatedTransaction.IsPaid;
            transaction.Date = updatedTransaction.Date;
            newAccount.Balance += GetBalanceChange(updatedTransaction);

            await db.SaveChangesAsync();
            return Results.Ok(transaction);
        })
        .WithTags("Transactions")
        .WithSummary("Update a transaction")
        .WithDescription("Reverses the previous balance effect, applies the updated transaction to its account, and saves the changes.")
        .Produces<Transaction>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        app.MapDelete("/transactions/{id}", async (int id, AppDbContext db) =>
        {
            var transaction = await db.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (transaction is null)
            {
                return ApiResponses.NotFound("Transaction not found.");
            }

            if (transaction.Account is null)
            {
                return ApiResponses.Validation(nameof(transaction.AccountId), "Transaction account does not exist.");
            }

            transaction.Account.Balance -= GetBalanceChange(transaction);
            db.Transactions.Remove(transaction);
            await db.SaveChangesAsync();
            return Results.Ok(new ApiMessage("Transaction deleted successfully."));
        })
        .WithTags("Transactions")
        .WithSummary("Delete a transaction")
        .WithDescription("Deletes the transaction and reverses its effect on the linked account balance.")
        .Produces<ApiMessage>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError);
    }

    private static bool IsValidTransactionType(string type) => type is "Income" or "Expense";

    private static decimal GetBalanceChange(Transaction transaction) =>
        transaction.Type == "Income" ? transaction.Amount : -transaction.Amount;
}

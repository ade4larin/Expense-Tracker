public static class ApiResponses
{
    public static IResult Validation(string field, string detail) =>
        Results.ValidationProblem(
            new Dictionary<string, string[]> { [field] = new[] { detail } },
            title: "Validation failed");

    public static IResult NotFound(string detail) =>
        Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Resource not found", detail: detail);

    public static IResult Conflict(string detail) =>
        Results.Problem(statusCode: StatusCodes.Status409Conflict, title: "Conflict", detail: detail);
}

public sealed record ApiMessage(string Message);

public sealed record BudgetStatusResponse(
    int Id,
    int CategoryId,
    decimal Limit,
    DateOnly Time,
    decimal TotalSpent,
    decimal RemainingBudget);

public sealed record SavingsGoalProgressResponse(
    int Id,
    string Name,
    decimal Target,
    DateOnly Deadline,
    decimal Current,
    decimal Remaining);

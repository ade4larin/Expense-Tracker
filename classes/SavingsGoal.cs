public class SavingsGoal
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal Target { get; set; }
    public DateOnly Deadline { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
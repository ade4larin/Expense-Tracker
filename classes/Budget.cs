public class Budget
{
    public int Id { get; set; }

    public decimal Limit { get; set; }

    public DateOnly Time { get; set; }
    
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
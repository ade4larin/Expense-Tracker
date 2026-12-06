using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Transaction> Transactions { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Budget> Budgets { get; set; }

    public DbSet<SavingsGoal> SavingsGoals { get; set; }

    public DbSet<Account> Accounts { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>()
            .Property(account => account.Balance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Category>()
            .HasIndex(category => category.Name)
            .IsUnique();

        modelBuilder.Entity<Transaction>(transaction =>
        {
            transaction.Property(item => item.Amount).HasPrecision(18, 2);
            transaction.HasIndex(item => item.AccountId);
            transaction.HasIndex(item => item.CategoryId);
            transaction.HasIndex(item => item.Date);
            transaction.HasOne(item => item.Account)
                .WithMany()
                .HasForeignKey(item => item.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
            transaction.HasOne(item => item.Category)
                .WithMany()
                .HasForeignKey(item => item.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Budget>(budget =>
        {
            budget.Property(item => item.Limit).HasPrecision(18, 2);
            budget.HasOne(item => item.Category)
                .WithMany()
                .HasForeignKey(item => item.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SavingsGoal>(goal =>
        {
            goal.Property(item => item.Target).HasPrecision(18, 2);
            goal.HasOne(item => item.Category)
                .WithMany()
                .HasForeignKey(item => item.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
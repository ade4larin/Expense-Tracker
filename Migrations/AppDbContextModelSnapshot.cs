using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ExpenseTracker.Api.Migrations;

[DbContext(typeof(AppDbContext))]
public partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.15");
        modelBuilder.HasAnnotation("Relational:MaxIdentifierLength", 63);
        modelBuilder.HasAnnotation(
            "Npgsql:ValueGenerationStrategy",
            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
        ConfigureModel(modelBuilder);
    }

    internal static void ConfigureModel(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity("Account", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer");
            entity.Property<decimal>("Balance")
                .HasPrecision(18, 2)
                .HasColumnType("numeric(18,2)");
            entity.Property<string>("Name")
                .IsRequired()
                .HasColumnType("text");
            entity.Property<string>("Type")
                .IsRequired()
                .HasColumnType("text");
            entity.HasKey("Id");
            entity.ToTable("Accounts");
        });

        modelBuilder.Entity("Category", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer");
            entity.Property<string>("Name")
                .IsRequired()
                .HasColumnType("text");
            entity.HasKey("Id");
            entity.HasIndex("Name").IsUnique();
            entity.ToTable("Categories");
        });

        modelBuilder.Entity("Budget", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer");
            entity.Property<int>("CategoryId")
                .HasColumnType("integer");
            entity.Property<decimal>("Limit")
                .HasPrecision(18, 2)
                .HasColumnType("numeric(18,2)");
            entity.Property<DateOnly>("Time")
                .HasColumnType("date");
            entity.HasKey("Id");
            entity.HasIndex("CategoryId");
            entity.ToTable("Budgets");
        });

        modelBuilder.Entity("SavingsGoal", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer");
            entity.Property<int>("CategoryId")
                .HasColumnType("integer");
            entity.Property<DateOnly>("Deadline")
                .HasColumnType("date");
            entity.Property<string>("Name")
                .IsRequired()
                .HasColumnType("text");
            entity.Property<decimal>("Target")
                .HasPrecision(18, 2)
                .HasColumnType("numeric(18,2)");
            entity.HasKey("Id");
            entity.HasIndex("CategoryId");
            entity.ToTable("SavingsGoals");
        });

        modelBuilder.Entity("Transaction", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer");
            entity.Property<int>("AccountId")
                .HasColumnType("integer");
            entity.Property<decimal>("Amount")
                .HasPrecision(18, 2)
                .HasColumnType("numeric(18,2)");
            entity.Property<int>("CategoryId")
                .HasColumnType("integer");
            entity.Property<DateOnly>("Date")
                .HasColumnType("date");
            entity.Property<bool>("IsPaid")
                .HasColumnType("boolean");
            entity.Property<string>("Type")
                .IsRequired()
                .HasColumnType("text");
            entity.HasKey("Id");
            entity.HasIndex("AccountId");
            entity.HasIndex("CategoryId");
            entity.HasIndex("Date");
            entity.ToTable("Transactions");
        });

        modelBuilder.Entity("Budget", entity =>
        {
            entity.HasOne("Category", "Category")
                .WithMany()
                .HasForeignKey("CategoryId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            entity.Navigation("Category");
        });

        modelBuilder.Entity("SavingsGoal", entity =>
        {
            entity.HasOne("Category", "Category")
                .WithMany()
                .HasForeignKey("CategoryId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            entity.Navigation("Category");
        });

        modelBuilder.Entity("Transaction", entity =>
        {
            entity.HasOne("Account", "Account")
                .WithMany()
                .HasForeignKey("AccountId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            entity.HasOne("Category", "Category")
                .WithMany()
                .HasForeignKey("CategoryId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            entity.Navigation("Account");
            entity.Navigation("Category");
        });
    }
}

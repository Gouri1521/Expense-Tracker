using ExpenseTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MonthlyBudget> MonthlyBudgets => Set<MonthlyBudget>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasIndex(x => x.NormalizedEmail).IsUnique();
            entity.Property(x => x.CreatedAt).HasColumnType("datetime(6)");
            entity.Property(x => x.UpdatedAt).HasColumnType("datetime(6)");
            entity.Property(x => x.Version).IsConcurrencyToken();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasIndex(x => x.NormalizedName).IsUnique();
            entity.Property(x => x.Version).IsConcurrencyToken();
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.ToTable("Expenses");
            entity.HasIndex(x => new { x.UserId, x.ExpenseDate });
            entity.HasIndex(x => x.CategoryId);
            entity.Property(x => x.Amount).HasPrecision(14, 2);
            entity.Property(x => x.CreatedAt).HasColumnType("datetime(6)");
            entity.Property(x => x.UpdatedAt).HasColumnType("datetime(6)");
            entity.Property(x => x.Version).IsConcurrencyToken();

            entity.HasOne(x => x.Category)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MonthlyBudget>(entity =>
        {
            entity.ToTable("MonthlyBudgets");
            entity.HasIndex(x => new { x.UserId, x.Year, x.Month }).IsUnique();
            entity.Property(x => x.Amount).HasPrecision(14, 2);
            entity.Property(x => x.CreatedAt).HasColumnType("datetime(6)");
            entity.Property(x => x.UpdatedAt).HasColumnType("datetime(6)");
            entity.Property(x => x.Version).IsConcurrencyToken();

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

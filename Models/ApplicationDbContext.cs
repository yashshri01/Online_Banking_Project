using Microsoft.EntityFrameworkCore;
using OnlineBankingFinal.Models;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<AccountType> AccountTypes { get; set; }
    public DbSet<TransactionType> TransactionTypes { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Beneficiary> Beneficiaries { get; set; }
    public DbSet<Admin> Admins { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Custom configuration for Account entity
        modelBuilder.Entity<Account>()
            .HasKey(a => a.AccountNumber); // Ensure the key is correctly defined if it's not using convention

        // Set precision and scale for decimal properties in Account, Transaction, and User
        modelBuilder.Entity<Account>()
            .Property(a => a.Balance)
            .HasColumnType("decimal(18,2)"); // Set precision 18 and scale 2 for Balance

        modelBuilder.Entity<Transaction>()
            .Property(t => t.Amount)
            .HasColumnType("decimal(18,2)"); // Set precision 18 and scale 2 for Amount

        modelBuilder.Entity<User>()
            .Property(u => u.GrossAnnualIncome)
            .HasColumnType("decimal(18,2)"); // Set precision 18 and scale 2 for GrossAnnualIncome

        // Seed default Account Types (Saving, Current, Zero Balance)
        modelBuilder.Entity<AccountType>().HasData(
            new AccountType { AccountTypeID = 1, AccountTypeName = "Saving" },
            new AccountType { AccountTypeID = 2, AccountTypeName = "Current" },
            new AccountType { AccountTypeID = 3, AccountTypeName = "Zero Balance" }
        );

        // Seed default Transaction Types (NEFT, RTGS, IMPS)
        modelBuilder.Entity<TransactionType>().HasData(
            new TransactionType { TransactionTypeID = 1, TransactionTypeName = "NEFT" },
            new TransactionType { TransactionTypeID = 2, TransactionTypeName = "RTGS" },
            new TransactionType { TransactionTypeID = 3, TransactionTypeName = "IMPS" }
        );

        
    }
}

// Database models and EF Core context for the exchange office system
// Three tables: Users, Wallets, Transactions

using Microsoft.EntityFrameworkCore;

namespace ExchangeAPI.Data;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

public class Wallet
{
    public int WalletId { get; set; }
    public int UserId { get; set; }
    public string CurrencyCode { get; set; } = "";
    public decimal Amount { get; set; }
    public User User { get; set; } = null!;
}

public class Transaction
{
    public int TransactionId { get; set; }
    public int UserId { get; set; }
    public string Type { get; set; } = "";
    public string CurrencyCode { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal Rate { get; set; } 
    public decimal PlnEquivalent { get; set; }
    public DateTime Timestamp { get; set; }
    public User User { get; set; } = null!;
}

public class ExchangeDbContext : DbContext
{
    public ExchangeDbContext(DbContextOptions<ExchangeDbContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Wallet>().HasIndex(w => new { w.UserId, w.CurrencyCode }).IsUnique();
        mb.Entity<Transaction>().HasIndex(t => t.UserId);
    }
}

using SQLite;

namespace MauiApp.Models;

public class Account
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100), NotNull]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)]
    public string AccountType { get; set; } = string.Empty; // e.g. Checking, Savings, Credit, Investment

    [MaxLength(10)]
    public string Currency { get; set; } = "USD";

    public decimal Balance { get; set; }

    [MaxLength(250)]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Ignore]
    public List<Transaction> Transactions { get; set; } = [];

    [Ignore]
    public string BalanceFormatted => Balance.ToString("C2");
}

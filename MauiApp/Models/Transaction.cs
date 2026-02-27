using SQLite;

namespace MauiApp.Models;

public class Transaction
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int AccountId { get; set; }

    [NotNull]
    public decimal Amount { get; set; }

    [MaxLength(50), NotNull]
    public string Type { get; set; } = string.Empty; // Income, Expense, Transfer

    [MaxLength(100)]
    public string Category { get; set; } = string.Empty; // e.g. Food, Salary, Rent, Utilities

    [MaxLength(250)]
    public string? Description { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Ignore]
    public string AmountFormatted => (Type == "Income" ? "+৳" : "-৳") + Amount.ToString("N2");

    [Ignore]
    public string DateFormatted => Date.ToString("MMM dd, yyyy");
}

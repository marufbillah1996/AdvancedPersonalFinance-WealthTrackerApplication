using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp.Models;
using MauiApp.Services;
using System.Collections.ObjectModel;

namespace MauiApp.ViewModels;

public partial class TransactionsViewModel : ObservableObject, IQueryAttributable
{
    private readonly DatabaseService _databaseService;

    public ObservableCollection<Transaction> Transactions { get; } = [];

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial int AccountId { get; set; }

    [ObservableProperty]
    public partial string AccountName { get; set; } = string.Empty;

    // ── New-transaction form fields ──

    [ObservableProperty]
    public partial decimal NewAmount { get; set; }

    [ObservableProperty]
    public partial string NewType { get; set; } = "Expense";

    [ObservableProperty]
    public partial string NewCategory { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string NewDescription { get; set; } = string.Empty;

    [ObservableProperty]
    public partial DateTime NewDate { get; set; } = DateTime.Today;

    public TransactionsViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("AccountId", out var id))
            AccountId = Convert.ToInt32(id);

        if (query.TryGetValue("AccountName", out var name))
        {
            AccountName = name?.ToString() ?? string.Empty;
            OnPropertyChanged(nameof(PageTitle));
        }
    }

    public string PageTitle => $"Transactions – {AccountName}";

    public decimal TotalIncome => Transactions.Where(t => t.Type == "Income").Sum(t => t.Amount);
    public decimal TotalExpense => Transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount);
    public string TotalIncomeFormatted => "+৳" + TotalIncome.ToString("N2");
    public string TotalExpenseFormatted => "-৳" + TotalExpense.ToString("N2");

    [RelayCommand]
    private async Task LoadTransactionsAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            var transactions = await _databaseService.GetTransactionsByAccountAsync(AccountId);
            Transactions.Clear();
            foreach (var t in transactions)
                Transactions.Add(t);
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(TotalIncome));
            OnPropertyChanged(nameof(TotalExpense));
            OnPropertyChanged(nameof(TotalIncomeFormatted));
            OnPropertyChanged(nameof(TotalExpenseFormatted));
        }
    }

    [RelayCommand]
    private async Task AddTransactionAsync()
    {
        if (NewAmount == 0 || string.IsNullOrWhiteSpace(NewType)) return;

        var transaction = new Transaction
        {
            AccountId = AccountId,
            Amount = NewAmount,
            Type = NewType,
            Category = NewCategory.Trim(),
            Description = string.IsNullOrWhiteSpace(NewDescription) ? null : NewDescription.Trim(),
            Date = NewDate
        };

        await _databaseService.SaveTransactionAsync(transaction);

        // Update the parent account balance
        var account = await _databaseService.GetAccountAsync(AccountId);
        if (account is not null)
        {
            account.Balance += transaction.Type == "Income" ? transaction.Amount : -transaction.Amount;
            await _databaseService.SaveAccountAsync(account);
        }

        // Reset form
        NewAmount = 0;
        NewType = "Expense";
        NewCategory = string.Empty;
        NewDescription = string.Empty;
        NewDate = DateTime.Today;

        await LoadTransactionsAsync();
    }

    [RelayCommand]
    private async Task DeleteTransactionAsync(Transaction transaction)
    {
        if (transaction is null) return;

        // Reverse the balance impact
        var account = await _databaseService.GetAccountAsync(AccountId);
        if (account is not null)
        {
            account.Balance -= transaction.Type == "Income" ? transaction.Amount : -transaction.Amount;
            await _databaseService.SaveAccountAsync(account);
        }

        await _databaseService.DeleteTransactionAsync(transaction);
        await LoadTransactionsAsync();
    }
}

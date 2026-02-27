using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp.Models;
using MauiApp.Services;
using System.Collections.ObjectModel;

namespace MauiApp.ViewModels;

public partial class AccountsViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;

    public ObservableCollection<Account> Accounts { get; } = [];

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial string NewAccountName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string NewAccountType { get; set; } = "Checking";

    public AccountsViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public decimal TotalBalance => Accounts.Sum(a => a.Balance);
    public int AccountCount => Accounts.Count;
    public string TotalBalanceFormatted => TotalBalance.ToString("C2");
    public string AccountSummary => $"{AccountCount} account(s) tracked";

    [RelayCommand]
    private async Task LoadAccountsAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            var accounts = await _databaseService.GetAccountsAsync();
            Accounts.Clear();
            foreach (var account in accounts)
                Accounts.Add(account);
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(TotalBalance));
            OnPropertyChanged(nameof(AccountCount));
            OnPropertyChanged(nameof(TotalBalanceFormatted));
            OnPropertyChanged(nameof(AccountSummary));
        }
    }

    [RelayCommand]
    private async Task AddAccountAsync()
    {
        if (string.IsNullOrWhiteSpace(NewAccountName)) return;

        var account = new Account
        {
            Name = NewAccountName.Trim(),
            AccountType = NewAccountType
        };

        await _databaseService.SaveAccountAsync(account);

        NewAccountName = string.Empty;
        NewAccountType = "Checking";

        await LoadAccountsAsync();
    }

    [RelayCommand]
    private async Task DeleteAccountAsync(Account account)
    {
        if (account is null) return;
        await _databaseService.DeleteAccountAsync(account);
        await LoadAccountsAsync();
    }
}

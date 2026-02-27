using MauiApp.Models;
using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class AccountsPage : ContentPage
{
    public AccountsPage(AccountsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is AccountsViewModel vm)
            vm.LoadAccountsCommand.Execute(null);
    }

    private async void OnAccountTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is Account account)
        {
            await Shell.Current.GoToAsync($"{nameof(TransactionsPage)}?AccountId={account.Id}&AccountName={account.Name}");
        }
    }
}

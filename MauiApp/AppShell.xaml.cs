using MauiApp.Views;

namespace MauiApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(TransactionsPage), typeof(TransactionsPage));
        }
    }
}

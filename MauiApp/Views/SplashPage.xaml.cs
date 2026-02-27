namespace MauiApp.Views;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RunEntranceAnimationsAsync();
    }

    private async Task RunEntranceAnimationsAsync()
    {
        // Reset all elements to initial (hidden) state
        LogoContainer.Opacity = 0;
        LogoContainer.TranslationY = -30;
        LogoContainer.Scale = 0.9;

        FeaturesContainer.Opacity = 0;
        FeaturesContainer.TranslationY = 50;

        Feature1.Opacity = 0;
        Feature1.TranslationX = -30;
        Feature2.Opacity = 0;
        Feature2.TranslationX = -30;
        Feature3.Opacity = 0;
        Feature3.TranslationX = -30;

        ButtonContainer.Opacity = 0;
        ButtonContainer.TranslationY = 40;

        await Task.Delay(180);

        // 1 — Logo slides in from top
        await Task.WhenAll(
            LogoContainer.FadeTo(1, 750, Easing.CubicOut),
            LogoContainer.TranslateTo(0, 0, 750, Easing.CubicOut),
            LogoContainer.ScaleTo(1, 750, Easing.SpringOut)
        );

        // Start subtle icon pulse loop (fire-and-forget)
        _ = PulseIconAsync();

        await Task.Delay(120);

        // 2 — Feature cards slide in one by one (staggered)
        FeaturesContainer.Opacity = 1;
        FeaturesContainer.TranslationY = 0;

        var card1 = Task.WhenAll(
            Feature1.FadeTo(1, 450, Easing.CubicOut),
            Feature1.TranslateTo(0, 0, 450, Easing.CubicOut));

        await Task.Delay(100);

        var card2 = Task.WhenAll(
            Feature2.FadeTo(1, 450, Easing.CubicOut),
            Feature2.TranslateTo(0, 0, 450, Easing.CubicOut));

        await Task.Delay(100);

        var card3 = Task.WhenAll(
            Feature3.FadeTo(1, 450, Easing.CubicOut),
            Feature3.TranslateTo(0, 0, 450, Easing.CubicOut));

        await Task.WhenAll(card1, card2, card3);
        await Task.Delay(100);

        // 3 — CTA button bounces in from bottom
        await Task.WhenAll(
            ButtonContainer.FadeTo(1, 500, Easing.CubicOut),
            ButtonContainer.TranslateTo(0, 0, 500, Easing.SpringOut)
        );
    }

    private async Task PulseIconAsync()
    {
        while (IsVisible)
        {
            await LogoContainer.ScaleTo(1.04, 900, Easing.SinInOut);
            await LogoContainer.ScaleTo(1.00, 900, Easing.SinInOut);
            await Task.Delay(600);
        }
    }

    private async void OnGetStartedClicked(object sender, EventArgs e)
    {
        GetStartedButton.IsEnabled = false;

        // Button press feedback
        await GetStartedButton.ScaleTo(0.95, 80, Easing.CubicIn);
        await GetStartedButton.ScaleTo(1.00, 80, Easing.CubicOut);

        // Fade the whole page out then swap to AppShell
        await this.FadeTo(0, 380, Easing.CubicIn);

        Application.Current!.Windows[0].Page = new AppShell();
    }
}

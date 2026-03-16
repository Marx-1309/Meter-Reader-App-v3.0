using SampleMauiMvvmApp.Services;
using SampleMauiMvvmApp.ViewModels;

namespace SampleMauiMvvmApp.Views.SecurityPages;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        vm.IsDarkMode = ThemeService.IsDark;
    }

    private void OnThemeToggled(object sender, ToggledEventArgs e)
    {
        ThemeService.Apply(e.Value ? AppTheme.Dark : AppTheme.Light);
    }
}

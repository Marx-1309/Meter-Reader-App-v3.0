using SampleMauiMvvmApp.Services;

namespace SampleMauiMvvmApp;

public partial class App : Application
{
    // Static UserInfo used by ViewModels (LoadingViewModel, LogoutViewModel, OnboardingViewModel)
    public static UserInfo? UserInfo { get; set; }

    public App()
    {
        InitializeComponent();
        ThemeService.ApplySaved();
        MainPage = new AppShell();
    }
}

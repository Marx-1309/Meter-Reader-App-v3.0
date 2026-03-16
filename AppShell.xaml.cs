using SampleMauiMvvmApp.Services;

namespace SampleMauiMvvmApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        LoadUserInfo();
        ThemeSwitch.IsToggled = ThemeService.IsDark;

        Routing.RegisterRoute(nameof(Views.CustomerDetailPage), typeof(Views.CustomerDetailPage));
        Routing.RegisterRoute(nameof(Views.ExceptionReadingListPage), typeof(Views.ExceptionReadingListPage));
        Routing.RegisterRoute(nameof(Views.ListOfReadingByMonthPage), typeof(Views.ListOfReadingByMonthPage));
        Routing.RegisterRoute(nameof(Views.NotesListPage), typeof(Views.NotesListPage));
        Routing.RegisterRoute(nameof(Views.NotesDetailsPage), typeof(Views.NotesDetailsPage));
        Routing.RegisterRoute(nameof(Views.SyncNewCustomersPage), typeof(Views.SyncNewCustomersPage));
        Routing.RegisterRoute(nameof(Views.ReflushPage), typeof(Views.ReflushPage));
        Routing.RegisterRoute(nameof(Views.CustomerMapPage), typeof(Views.CustomerMapPage));
        Routing.RegisterRoute(nameof(Views.UncapturedReadingsByAreaPage), typeof(Views.UncapturedReadingsByAreaPage));
        Routing.RegisterRoute(nameof(Views.SecurityPages.LoginPage), typeof(Views.SecurityPages.LoginPage));
        Routing.RegisterRoute(nameof(Views.SynchronizationPage), typeof(Views.SynchronizationPage));
        Routing.RegisterRoute(nameof(Views.LoadNewExportPage), typeof(Views.LoadNewExportPage));
        Routing.RegisterRoute(nameof(Views.ScanNewExport), typeof(Views.ScanNewExport));
    }

    private void LoadUserInfo()
    {
        lblUsername.Text = Preferences.Default.Get("username", "Guest User");
        lblUserSite.Text = Preferences.Default.Get("userSite", "");
    }

    private void OnFooterThemeToggled(object sender, ToggledEventArgs e)
    {
        ThemeService.Apply(e.Value ? AppTheme.Dark : AppTheme.Light);
    }
}

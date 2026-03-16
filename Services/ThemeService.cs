namespace SampleMauiMvvmApp.Services;

public static class ThemeService
{
    private const string ThemeKey = "app_theme";

    public static AppTheme CurrentTheme => 
        (AppTheme)Preferences.Default.Get(ThemeKey, (int)AppTheme.Unspecified);

    public static void Apply(AppTheme theme)
    {
        Application.Current!.UserAppTheme = theme;
        Preferences.Default.Set(ThemeKey, (int)theme);
    }

    public static void Toggle()
    {
        var next = Application.Current!.UserAppTheme == AppTheme.Dark
            ? AppTheme.Light
            : AppTheme.Dark;
        Apply(next);
    }

    public static void ApplySaved()
    {
        var saved = CurrentTheme;
        if (saved != AppTheme.Unspecified)
            Application.Current!.UserAppTheme = saved;
    }

    public static bool IsDark => Application.Current?.UserAppTheme == AppTheme.Dark
        || (Application.Current?.UserAppTheme == AppTheme.Unspecified
            && Application.Current?.RequestedTheme == AppTheme.Dark);
}

using maui_demo.Services;
using maui_demo.ViewModels;
using Microsoft.Extensions.Logging;

namespace maui_demo;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<IApplicationService, MockApplicationService>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<ApplicationsViewModel>();
        builder.Services.AddTransient<ApplicationDetailViewModel>();
        builder.Services.AddTransient<NewApplicationViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();

        builder.Services.AddTransient<Pages.LoginPage>();
        builder.Services.AddTransient<Pages.DashboardPage>();
        builder.Services.AddTransient<Pages.ApplicationsPage>();
        builder.Services.AddTransient<Pages.ApplicationDetailPage>();
        builder.Services.AddTransient<Pages.NewApplicationPage>();
        builder.Services.AddTransient<Pages.ProfilePage>();

        builder.Services.AddSingleton<AppShell>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}

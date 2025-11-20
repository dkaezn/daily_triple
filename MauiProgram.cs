using Microsoft.Extensions.Logging;
using HabitTrackerApp.Services;
using HabitTrackerApp.Views;
using HabitTrackerApp.ViewModels;
using HabitTrackerApp.Views;

namespace HabitTrackerApp;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Add the authentication service
        builder.Services.AddSingleton<IAuthService, AuthService>();
		
        
        // Register your pages and viewmodels
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<LoginViewModel>();
        
        // Register your existing HabitTracker page and its ViewModel (if you have one)
        builder.Services.AddTransient<CalendarView>();
        // If you have a ViewModel for HabitTracker, add it here:
        // builder.Services.AddTransient<HabitTrackerViewModel>();
        
        return builder.Build();
    }
}
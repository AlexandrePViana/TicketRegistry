using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MudBlazor;
using MudBlazor.Services;
using TicketRegistry.Data;
using TicketRegistry.Services;

namespace TicketRegistry
{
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

            builder.Services.AddMudServices(config =>
            {
                config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
                config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
            });
            builder.Services.AddMauiBlazorWebView();
#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
#endif

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "tickettabs.db");
            var connectionString = $"Filename={dbPath}";

            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlite(connectionString);
            });

            builder.Services.AddTransient<ProductService>();
            builder.Services.AddTransient<EventService>();
            builder.Services.AddTransient<TabService>();
            builder.Services.AddTransient<ReportingService>();
            builder.Services.AddTransient<LoginCodeService>();

            return builder.Build();
        }
    }
}

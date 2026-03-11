using MAUI_TicTacToe.Model.Service.Alert;
using MAUI_TicTacToe.Model.Service.History;
using MAUI_TicTacToe.ViewModel;
using Microsoft.Extensions.Logging;

namespace MAUI_TicTacToe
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

            builder.Services.AddSingleton<IAlertService, AlertService>();
            builder.Services.AddSingleton<IHistoryService, FakeHistoryService>(); // To use inMemory
            // builder.Services.AddSingleton<IHistoryService, HistoryService>(); // To use database
            builder.Services.AddSingleton<GameViewModel>();
            builder.Services.AddSingleton<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}

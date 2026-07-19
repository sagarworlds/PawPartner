using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using PuneStrayCare.Services;
using PuneStrayCare.ViewModels;
using PuneStrayCare.Views;

namespace PuneStrayCare;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Register Services
		builder.Services.AddSingleton<IDataService, DataService>();

		// Register ViewModels
		builder.Services.AddSingleton<MainViewModel>();
		builder.Services.AddSingleton<CensusViewModel>();
		builder.Services.AddSingleton<AmbulanceViewModel>();
		builder.Services.AddSingleton<FosterViewModel>();

		// Register Views
		builder.Services.AddSingleton<MainPage>();
		builder.Services.AddSingleton<CensusPage>();
		builder.Services.AddSingleton<AmbulancePage>();
		builder.Services.AddSingleton<FosterPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}

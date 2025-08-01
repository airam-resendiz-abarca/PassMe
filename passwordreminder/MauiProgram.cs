using Microsoft.Extensions.Logging;
#if ANDROID
using passwordreminder.Platforms.Android;
#endif
using CommunityToolkit.Maui;


namespace passwordreminder;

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

#if ANDROID
						
            builder.Services.AddSingleton<IBluetoothService, BluetoothService>();
#endif

        return builder.Build();
	}
}

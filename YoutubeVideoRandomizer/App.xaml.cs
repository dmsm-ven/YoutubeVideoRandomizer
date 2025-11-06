using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using YoutubeVideoRandomizer.Sevices;
using YoutubeVideoRandomizer.ViewModels;

namespace YoutubeVideoRandomizer;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private readonly IHost host;
    private readonly Mutex mutex;

    public App()
    {
        mutex = new Mutex(false, "PVYoutubeVideoRandomizer");

        if (!mutex.WaitOne())
        {
            Application.Current.Shutdown();
        }

        host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration(options =>
            {
                options.AddUserSecrets(this.GetType().Assembly);
            })
        .ConfigureServices((context, services) =>
        {
            string apiKey = context.Configuration.GetSection("YOUTUBE_API_KEY").Value ?? throw new Exception("api key not provided");
            services.AddSingleton(x => new YoutubeVideoRandomizerClient(apiKey));
            services.AddSingleton<ISettingsDataStorage, JsonSeetingsDataStorage>(x => new JsonSeetingsDataStorage("settings_data.json"));
            services.AddSingleton<MainWindowViewModel>();
        })
        .Build();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        var vm = host.Services.GetService<MainWindowViewModel>();
        Application.Current.MainWindow = new MainWindow();
        Application.Current.MainWindow.DataContext = vm;
        Application.Current.MainWindow.Show();
    }
}

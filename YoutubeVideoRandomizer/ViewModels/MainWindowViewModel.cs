using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using System.Diagnostics;
using YoutubeVideoRandomizer.Data;
using YoutubeVideoRandomizer.Sevices;

namespace YoutubeVideoRandomizer.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly YoutubeVideoRandomizerClient youtubeClient;
    private readonly ISettingsDataStorage settingsStorage;
    [ObservableProperty]
    private string title;

    [ObservableProperty]
    private string sourceChannel;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OpenLastUriInBrowserCommand))]
    private string outputVideoUri = "https://www.youtube.com/watch?v=";

    [ObservableProperty]
    private bool isInstantOpenUri = true;

    private bool HasOutputVideoUri => !string.IsNullOrWhiteSpace(outputVideoUri) && outputVideoUri != "https://www.youtube.com/watch?v=";

    [ObservableProperty]
    private string errorMessage;

    public MainWindowViewModel(YoutubeVideoRandomizerClient youtubeClient, ISettingsDataStorage settingsStorage)
    {
        this.youtubeClient = youtubeClient;
        this.settingsStorage = settingsStorage;
    }

    [RelayCommand]
    private async Task GetRandomVideo()
    {
        Stopwatch sw = Stopwatch.StartNew();

        Title = "Загрузка списка видео ...";
        int totalVideoCount = 0;
        try
        {
            var randomVideo = await youtubeClient.GetRandomVideo(SourceChannel);
            OutputVideoUri = randomVideo;
            ErrorMessage = "";

            if (IsInstantOpenUri)
            {
                OpenLastUriInBrowserCommand.Execute(null);
            }

            await settingsStorage.Save(new SettingsData() { LastChannel = SourceChannel });
        }
        catch (Exception ex)
        {
            Title = "Ошибка загрузки";
            OutputVideoUri = "";
            ErrorMessage = ex.Message;
        }
        finally
        {
            Title = $"Список видео канала загружен (всего {youtubeClient.LastScannedChannelTotalVideos}). Загрузка списка заняла: {sw.Elapsed.Humanize()}";
        }
    }

    [RelayCommand(CanExecute = nameof(HasOutputVideoUri))]
    private void OpenLastUriInBrowser()
    {
        Process.Start(new ProcessStartInfo(OutputVideoUri) { UseShellExecute = true });
    }

    [RelayCommand]
    private async Task Loaded()
    {
        var settings = await settingsStorage.Load();
        SourceChannel = settings.LastChannel;
    }
}

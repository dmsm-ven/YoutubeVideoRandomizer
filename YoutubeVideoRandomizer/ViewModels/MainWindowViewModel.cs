using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using System.Collections.ObjectModel;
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

    [ObservableProperty]
    private ObservableCollection<HistoryItem> historyItems = new();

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
        try
        {
            var randomVideo = await youtubeClient.GetRandomVideo(SourceChannel);
            this.SourceChannel = youtubeClient.LastScannedChannel.CustomUri;
            OutputVideoUri = randomVideo;
            ErrorMessage = "";

            if (IsInstantOpenUri)
            {
                OpenLastUriInBrowserCommand.Execute(null);
            }

            await SaveHistoryData();
        }
        catch (Exception ex)
        {
            Title = "Ошибка загрузки";
            OutputVideoUri = "";
            ErrorMessage = ex.Message;
        }
        finally
        {
            Title = $"Список видео канала загружен (всего {youtubeClient.LastScannedChannel.VideoCount}). Загрузка списка заняла: {sw.Elapsed.Humanize()}";
        }
    }

    private async Task SaveHistoryData()
    {
        var settingsData = await settingsStorage.Load();
        var settingItem = settingsData.HistoryItems.FirstOrDefault(i => i.CustomUri == SourceChannel);
        var channelItem = youtubeClient.LastScannedChannel;

        if (settingItem != null)
        {
            settingItem.Name = channelItem.Name;
            settingItem.VideoCount = channelItem.VideoCount;
            settingItem.LastRequestDateTime = DateTime.Now;
            settingItem.CustomUri = channelItem.CustomUri;
        }
        else
        {
            settingsData.HistoryItems.Add(new ()
            {
                ChannelId = SourceChannel,
                Name = channelItem.Name,
                VideoCount = channelItem.VideoCount,
                LastRequestDateTime = DateTime.Now,
                CustomUri = channelItem.CustomUri,
            });
        }

        await settingsStorage.Save(settingsData);
        await ReloadHistoryItems();
    }

    [RelayCommand(CanExecute = nameof(HasOutputVideoUri))]
    private void OpenLastUriInBrowser()
    {
        Process.Start(new ProcessStartInfo(OutputVideoUri) { UseShellExecute = true });
    }

    [RelayCommand]
    private async Task Loaded()
    {
        await ReloadHistoryItems();
    }

    private async Task ReloadHistoryItems()
    {
        HistoryItems.Clear();

        var settings = await settingsStorage.Load();

        foreach (var item in settings.HistoryItems.OrderByDescending(i => i.LastRequestDateTime))
        {
            var hItem = HistoryItem.CreateFromChannel(item);
            hItem.OnSelect += () => SourceChannel = item.CustomUri ?? string.Empty;
            HistoryItems.Add(hItem);      
        }
    }
}

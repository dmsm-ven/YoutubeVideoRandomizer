using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json.Serialization;

namespace YoutubeVideoRandomizer.Data;

public partial class HistoryItem : ObservableObject
{
    public event Action OnSelect;
    public string ChannelName { get; set; }
    public string ChannelUri { get; set; }
    public string PreviewImage => Path.Combine(Environment.CurrentDirectory, "preview_images", $"{ChannelUri}.jpg");

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PreviewImage))]
    private string channelId;
    public DateTime LastRequestDateTime { get; set; }
    public int LastRequestVideoCount { get; set; }
    [RelayCommand]
    private void SelectChannel()
    {
        OnSelect?.Invoke();
    }

    public static HistoryItem CreateFromChannel(YoutubeChannelModel channel)
    {
        return new HistoryItem()
        {
            ChannelName = channel.Name,
            ChannelId = channel.ChannelId,
            ChannelUri = channel.CustomUri,
            LastRequestDateTime = channel.LastRequestDateTime,
            LastRequestVideoCount = channel.VideoCount
        };
    }
}

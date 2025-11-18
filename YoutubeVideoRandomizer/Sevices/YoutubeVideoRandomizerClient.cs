using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using YoutubeVideoRandomizer.Data;

namespace YoutubeVideoRandomizer.Sevices;

public class YoutubeVideoRandomizerClient
{
    private static readonly Random random = new();
    private readonly Dictionary<string, List<string>> channelsVideos = new();
    private readonly Dictionary<string, string> channelUriToIdMap = new();
    private readonly YouTubeService youtubeService;
    private readonly string apiKey;

    public YoutubeChannelModel LastScannedChannel { get; private set;  }

    public YoutubeVideoRandomizerClient(string apiKey)
    {
        youtubeService = new YouTubeService(new BaseClientService.Initializer()
        {
            ApiKey = apiKey,
            ApplicationName = "YouTubeRandomVideoFetcher"
        });
        this.apiKey = apiKey;
    }

    public async Task<string> GetRandomVideo(string channelUri)
    {
        if (!channelUriToIdMap.ContainsKey(channelUri))
        {
            await FillChannelUriMap(channelUri);
        }

        string channelId = channelUriToIdMap[channelUri];
        if (!channelsVideos.ContainsKey(channelId))
        {
            var info = await DownloadPreviewImageAndGetInfo(channelId);

            await FillChannelVideos(channelId);

            LastScannedChannel = new YoutubeChannelModel()
            {
                VideoCount = channelsVideos[channelId].Count,
                ChannelId = channelId,
                Name = info.items[0].snippet.title,
                CustomUri = info.items[0].snippet.customUrl.Replace("@", "")
            };
        }

        var randomVideoId = channelsVideos[channelId][random.Next(channelsVideos[channelId].Count)];
        var videoUrl = $"https://www.youtube.com/watch?v={randomVideoId}";
        return videoUrl;
    }

    private async Task<YoutubeChannelInfo> DownloadPreviewImageAndGetInfo(string channelId)
    {
        string uri = $"https://www.googleapis.com/youtube/v3/channels?part=snippet&id={channelId}&key={this.apiKey}";
        using var client = new HttpClient();
        var response = await client.GetFromJsonAsync<YoutubeChannelInfo>(uri);

        string saveLocation = Path.Combine($"preview_images/{response.items[0].snippet.customUrl.Replace("@", "")}.jpg");

        if (!File.Exists(saveLocation))
        {
            using var fs = new FileStream(saveLocation, FileMode.CreateNew);
            var thumbnailBytes = await client.GetByteArrayAsync(response.items[0].snippet.thumbnails.high.url);
            await fs.WriteAsync(thumbnailBytes);
        }
        return response;

    }

    private async Task FillChannelUriMap(string channelUri)
    {
        var searchRequest = youtubeService.Search.List("snippet");
        searchRequest.Q = channelUri;
        searchRequest.Type = "channel";
        searchRequest.MaxResults = 1;

        var searchResponse = await searchRequest.ExecuteAsync();
        var channelId = searchResponse.Items.FirstOrDefault()?.Snippet.ChannelId ?? throw new Exception($"Ошибка поиска канала {channelUri}.");
        channelUriToIdMap[channelUri] = channelId;
    }

    private async Task FillChannelVideos(string channelId)
    {
        string nextPageToken = null;
        channelsVideos[channelId] = new();

        do
        {
            var searchRequest = youtubeService.Search.List("id");
            searchRequest.ChannelId = channelId;
            searchRequest.Type = "video";
            searchRequest.MaxResults = 50;
            searchRequest.PageToken = nextPageToken;

            var searchResponse = await searchRequest.ExecuteAsync();

            foreach (var item in searchResponse.Items)
            {
                if (item.Id.Kind == "youtube#video")
                {
                    channelsVideos[channelId].Add(item.Id.VideoId);
                }
            }

            nextPageToken = searchResponse.NextPageToken;
        }
        while (nextPageToken != null);  
    }

}
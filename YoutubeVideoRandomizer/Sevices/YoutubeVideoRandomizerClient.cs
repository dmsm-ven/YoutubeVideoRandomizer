using Google.Apis.Services;
using Google.Apis.YouTube.v3;

namespace YoutubeVideoRandomizer.Sevices;

public class YoutubeVideoRandomizerClient
{
    private static readonly Random random = new();
    private readonly Dictionary<string, List<string>> channelsVideos = new();
    private readonly Dictionary<string, string> channelUriToIdMap = new();
    private readonly YouTubeService youtubeService;

    public int LastScannedChannelTotalVideos { get; private set; }

    public YoutubeVideoRandomizerClient(string apiKey)
    {
        youtubeService = new YouTubeService(new BaseClientService.Initializer()
        {
            ApiKey = apiKey,
            ApplicationName = "YouTubeRandomVideoFetcher"
        });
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
            await FillChannelVideos(channelId);
        }

        var randomVideoId = channelsVideos[channelId][random.Next(channelsVideos[channelId].Count)];
        var videoUrl = $"https://www.youtube.com/watch?v={randomVideoId}";
        return videoUrl;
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

        LastScannedChannelTotalVideos = channelsVideos[channelId].Count;
    }

}
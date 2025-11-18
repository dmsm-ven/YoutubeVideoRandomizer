namespace YoutubeVideoRandomizer.Data;
public class YoutubeChannelModel
{
    public string? ChannelId { get; set; }
    public string? Name { get; set; }
    public int VideoCount { get; set; }
    public string? CustomUri { get; set; }
    public DateTime LastRequestDateTime { get; set; }
}

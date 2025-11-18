
public class YoutubeChannelInfo
{
    public string kind { get; set; }
    public string etag { get; set; }
    public Pageinfo pageInfo { get; set; }
    public Item[] items { get; set; }
}

public class Pageinfo
{
    public int totalResults { get; set; }
    public int resultsPerPage { get; set; }
}

public class Item
{
    public string kind { get; set; }
    public string etag { get; set; }
    public string id { get; set; }
    public Snippet snippet { get; set; }
}

public class Snippet
{
    public string title { get; set; }
    public string description { get; set; }
    public string customUrl { get; set; }
    public DateTime publishedAt { get; set; }
    public Thumbnails thumbnails { get; set; }
    public Localized localized { get; set; }
    public string country { get; set; }
}

public class Thumbnails
{
    public Default _default { get; set; }
    public Medium medium { get; set; }
    public High high { get; set; }
}

public class Default
{
    public string url { get; set; }
    public int width { get; set; }
    public int height { get; set; }
}

public class Medium
{
    public string url { get; set; }
    public int width { get; set; }
    public int height { get; set; }
}

public class High
{
    public string url { get; set; }
    public int width { get; set; }
    public int height { get; set; }
}

public class Localized
{
    public string title { get; set; }
    public string description { get; set; }
}


/* JSON CLASS SOURCE EXAMPLE
{
    "kind": "youtube#channelListResponse",
  "etag": "1log8pdIEVWebmsKbIG67d9VcHk",
  "pageInfo": {
        "totalResults": 1,
    "resultsPerPage": 5
  },
  "items": [
    {
        "kind": "youtube#channel",
      "etag": "JgiietkyYJJXfLX8_2IBrt45qhc",
      "id": "UCJdcXmc0oMsDegJ817ZR4Vg",
      "snippet": {
            "title": "Наблюдатели",
        "description": "На канале мы наблюдаем за загадочными историями исчезновения людей, а так же расследуем загадочные преступления, рассказываем истории выживших жертв серийных убийц, а так же рассматриваем дела, где возможно была замешана мистика. \nПо вопросам рекламы и другим вопросам можно писать на почту: Nablydateliyt@gmail.com А+\n\nРег. А+.\n\n\n",
        "customUrl": "@nablydateli",
        "publishedAt": "2020-04-24T13:26:47.890279Z",
        "thumbnails": {
                "default": {
                    "url": "https://yt3.ggpht.com/ytc/AIdro_lOwPvPimkrBknOpmaf4hnixDVcBoJcodtQJOWS5oxl3Q=s88-c-k-c0x00ffffff-no-rj",
            "width": 88,
            "height": 88
                },
          "medium": {
                    "url": "https://yt3.ggpht.com/ytc/AIdro_lOwPvPimkrBknOpmaf4hnixDVcBoJcodtQJOWS5oxl3Q=s240-c-k-c0x00ffffff-no-rj",
            "width": 240,
            "height": 240
          },
          "high": {
                    "url": "https://yt3.ggpht.com/ytc/AIdro_lOwPvPimkrBknOpmaf4hnixDVcBoJcodtQJOWS5oxl3Q=s800-c-k-c0x00ffffff-no-rj",
            "width": 800,
            "height": 800
          }
            },
        "localized": {
                "title": "Наблюдатели",
          "description": "На канале мы наблюдаем за загадочными историями исчезновения людей, а так же расследуем загадочные преступления, рассказываем истории выживших жертв серийных убийц, а так же рассматриваем дела, где возможно была замешана мистика. \nПо вопросам рекламы и другим вопросам можно писать на почту: Nablydateliyt@gmail.com А+\n\nРег. А+.\n\n\n"
        },
        "country": "KZ"
      }
    }
  ]
}
*/
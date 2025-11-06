using System.IO;
using System.Text.Json;
using YoutubeVideoRandomizer.Data;

namespace YoutubeVideoRandomizer.Sevices;

public interface ISettingsDataStorage
{
    Task<SettingsData> Load();
    Task Save(SettingsData data);
}

public class JsonSeetingsDataStorage : ISettingsDataStorage
{
    private readonly string fileName;

    public JsonSeetingsDataStorage(string fileName)
    {
        this.fileName = fileName;
    }

    public async Task<SettingsData> Load()
    {
        try
        {
            var text = await File.ReadAllTextAsync(fileName);
            var data = JsonSerializer.Deserialize<SettingsData>(text)!;
            return data;
        }
        catch
        {
        }
        return new SettingsData();
    }

    public async Task Save(SettingsData data)
    {
        var text = JsonSerializer.Serialize(data);
        await File.WriteAllTextAsync(fileName, text);
    }
}
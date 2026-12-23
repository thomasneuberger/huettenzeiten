using System.Text.Json;
using System.Text.Json.Serialization;
using HuettenZeiten.Data.Models;
using Huettenzeiten.Web.Models;
using Microsoft.Extensions.Options;


namespace Huettenzeiten.Web.Services;

public class ConfigurationStorage(IOptions<ConfigurationSettings> configurationOptions) : IConfigurationStorage
{
    private const string ToursFilename = "tours.json";

    private ConfigurationSettings Settings => configurationOptions.Value;

    public async Task SaveTours(IReadOnlyList<Tour> tours)
    {
        var json = JsonSerializer.Serialize(tours.ToArray(), TourImportJsonContext.Default.TourArray);
        var filename = Path.Combine(GetConfigDirectory().FullName, ToursFilename);
        await File.WriteAllTextAsync(filename, json);
    }

    public async Task<IReadOnlyList<Tour>> LoadTours()
    {
        var filename = Path.Combine(GetConfigDirectory().FullName, ToursFilename);
        if (!File.Exists(filename))
        {
            return Array.Empty<Tour>();
        }

        await using var stream = File.OpenRead(filename);
        var tours = await JsonSerializer.DeserializeAsync(stream, TourImportJsonContext.Default.TourArray);
        return tours ?? Array.Empty<Tour>();
    }

    private DirectoryInfo GetConfigDirectory()
    {
        if (!Directory.Exists(Settings.StorageDirectory))
        {
            Directory.CreateDirectory(Settings.StorageDirectory);
        }

        return new DirectoryInfo(Settings.StorageDirectory);
    }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, WriteIndented = true)]
[JsonSerializable(typeof(Tour[]))]
internal partial class TourImportJsonContext : JsonSerializerContext;

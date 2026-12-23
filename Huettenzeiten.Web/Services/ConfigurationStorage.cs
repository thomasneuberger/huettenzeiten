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

    public async Task AddTour(string name)
    {
        var tours = await LoadTours();
        var newTour = new Tour
        {
            Id = tours.Any() ? tours.Max(t => t.Id) + 1 : 1,
            Name = name,
            Huts = []
        };
        var allTours = tours.Concat([newTour]).ToArray();
        await SaveTours(allTours);
    }

    public async Task RenameTour(int tourId, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var tours = await LoadTours();
        var tour = tours.FirstOrDefault(t => t.Id == tourId)
            ?? throw new InvalidOperationException($"Tour with ID {tourId} not found.");
        tour.Name = name.Trim();
        await SaveTours(tours);
    }

    public async Task RemoveTour(int tourId)
    {
        var tours = await LoadTours();
        var remainingTours = tours
            .Where(t => t.Id != tourId)
            .ToArray();
        await SaveTours(remainingTours);
    }

    public async Task AddHut(int tourId, int hutId, string hutName)
    {
        var tours = await LoadTours();
        var tour = tours.FirstOrDefault(t => t.Id == tourId);
        if (tour is null)
        {
            throw new InvalidOperationException($"Tour with ID {tourId} not found.");
        }

        var newHut = new Hut
        {
            Id = hutId,
            Name = hutName
        };
        tour.Huts.Add(newHut);
        await SaveTours(tours);
    }

    public async Task RemoveHut(int tourId, int hutId, string hutName)
    {
        var tours = await LoadTours();
        var tour = tours.FirstOrDefault(t => t.Id == tourId)
            ?? throw new InvalidOperationException($"Tour with ID {tourId} not found.");
        var hut = tour.Huts.FirstOrDefault(h => h.Id == hutId && h.Name == hutName)
            ?? throw new InvalidOperationException($"Hut with ID {hutId} and name '{hutName}' not found in tour {tourId}.");

        tour.Huts.Remove(hut);
        await SaveTours(tours);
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

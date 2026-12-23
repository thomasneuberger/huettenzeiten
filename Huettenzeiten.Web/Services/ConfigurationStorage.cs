using HuettenZeiten.Data.Models;
using Microsoft.JSInterop;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Huettenzeiten.Web.Services;

public class ConfigurationStorage(IJSRuntime jsRuntime) : IConfigurationStorage
{
    private const string ToursStorageKey = "huettenzeiten.tours";

    public async Task SaveTours(IReadOnlyList<Tour> tours)
    {
        var json = JsonSerializer.Serialize(tours.ToArray(), TourImportJsonContext.Default.TourArray);
        await jsRuntime.InvokeVoidAsync("localStorage.setItem", ToursStorageKey, json);
    }

    public async Task<IReadOnlyList<Tour>> LoadTours()
    {
        await using var reference = await jsRuntime.InvokeAsync<IJSStreamReference>("configurationStorage.getToursStream", ToursStorageKey);
        await using var stream = await reference.OpenReadStreamAsync(maxAllowedSize: 40 * 1024 * 1024);
        var tours = await JsonSerializer.DeserializeAsync(stream, TourImportJsonContext.Default.TourArray);
        return tours ?? Array.Empty<Tour>();
    }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Tour[]))]
internal partial class TourImportJsonContext : JsonSerializerContext;

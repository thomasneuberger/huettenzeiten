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
        var json = await jsRuntime.InvokeAsync<string>("localStorage.getItem", ToursStorageKey);
        if (string.IsNullOrWhiteSpace(json))
            return Array.Empty<Tour>();

        var tours = JsonSerializer.Deserialize(json, TourImportJsonContext.Default.TourArray);
        return tours ?? Array.Empty<Tour>();
    }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Tour[]))]
internal partial class TourImportJsonContext : JsonSerializerContext;

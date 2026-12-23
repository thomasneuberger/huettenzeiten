using System.Collections.Concurrent;
using System.Text.Json;
using Huettenzeiten.Web.Services;
using HuettenZeiten.Data.Models;
using Microsoft.JSInterop;
using MudBlazor;

namespace Huettenzeiten.Web.Pages;

public partial class Home(
    IConfigurationStorage configurationStorage,
    IJSRuntime jsRuntime,
    ISnackbar snackbar,
    ILogger<Home> logger)
{
    private readonly DateOnly _from = DateOnly.FromDateTime(DateTime.Today);
    private readonly DateOnly _until = DateOnly.FromDateTime(DateTime.Today.AddYears(1));

    private readonly List<Tour> _tours = new();
    private readonly IDictionary<int, IReadOnlyList<HutUsage>> _hutUsages = new ConcurrentDictionary<int, IReadOnlyList<HutUsage>>();

    protected override async Task OnInitializedAsync()
    {
        await LoadTours();
    }

    private async Task LoadTours()
    {
        _tours.Clear();
        _tours.AddRange(await configurationStorage.LoadTours());
    }

    private async Task ExportTourConfiguration()
    {
        var json = JsonSerializer.Serialize(_tours.ToArray(), TourImportJsonContext.Default.TourArray);
        await jsRuntime.InvokeVoidAsync("configurationStorage.downloadTours", "tours.json", json);
    }

    private async Task LoadTourUsages(Tour tour)
    {
        foreach (var hut in tour.Huts)
        {
            try
            {
                await using var response = await jsRuntime.InvokeAsync<IJSStreamReference>("hutUsages.get", hut.Id);
                await using var stream = await response.OpenReadStreamAsync(maxAllowedSize: 4 * 1024 * 1024);
                var hutUsages = await JsonSerializer.DeserializeAsync<HutUsage[]>(stream, JsonSerializerOptions.Web)
                    ?? throw new JsonException("The hut usages response was null.");
                _hutUsages[hut.Id] = hutUsages;

                StateHasChanged();
            }
            catch (Exception ex) when (ex is JSException or IOException or JsonException)
            {
                logger.LogError(ex, "Failed to load usages for hut '{HutName}' (ID: {HutId})", hut.Name, hut.Id);
                snackbar.Add($"Die Nutzungsdaten für '{hut.Name}' konnten nicht geladen werden.", Severity.Error);
            }
        }
    }
}

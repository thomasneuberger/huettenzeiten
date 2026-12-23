using HuettenZeiten.Data.Models;
using Huettenzeiten.Web.Services;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using MudBlazor;
using System.Text.Json;

namespace Huettenzeiten.Web.Pages;

public partial class Configuration(
    IConfigurationStorage configurationStorage,
    IJSRuntime jsRuntime)
{
    private const long MaxTourFileSize = 5 * 1024 * 1024;
    private readonly List<Tour> _tours = new();
    private MudFileUpload<IBrowserFile>? _tourFileUpload;
    private bool _validatingTourFile;
    private string? _tourFileMessage;
    private Severity _tourFileSeverity;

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

    private async Task ValidateTourFileAsync(InputFileChangeEventArgs args)
    {
        _validatingTourFile = true;
        _tourFileMessage = null;
        _tourFileSeverity = Severity.Error;

        try
        {
            var file = args.File;
            if (!file.Name.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                _tourFileMessage = "Bitte eine JSON-Datei auswählen.";
                return;
            }

            if (file.Size > MaxTourFileSize)
            {
                _tourFileMessage = "Die JSON-Datei darf höchstens 5 MiB groß sein.";
                return;
            }

            await using var stream = file.OpenReadStream(MaxTourFileSize);
            var tours = await JsonSerializer.DeserializeAsync(stream, TourImportJsonContext.Default.TourArray);
            if (tours is null || tours.Any(tour =>
                    tour is null || tour.Name is null || tour.Huts is null ||
                    tour.Huts.Any(hut => hut is null || hut.Name is null)))
            {
                _tourFileMessage = "Die Datei enthält kein gültiges Touren-Array.";
                return;
            }

            try
            {
                await configurationStorage.SaveTours(tours);
            }
            catch (JSException)
            {
                _tourFileMessage = "Die Touren konnten nicht im Browser gespeichert werden.";
                return;
            }

            _tourFileSeverity = Severity.Success;
            _tourFileMessage = $"{tours.Length} Tour(en) wurden im Browser gespeichert.";

            await LoadTours();
        }
        catch (JsonException)
        {
            _tourFileMessage = "Die Datei enthält kein gültiges Touren-Array.";
        }
        catch (IOException)
        {
            _tourFileMessage = "Die Datei konnte nicht gelesen werden.";
        }
        catch (JSException)
        {
            _tourFileMessage = "Die Datei konnte nicht gelesen werden.";
        }
        finally
        {
            if (_tourFileUpload is not null)
                await _tourFileUpload.ClearAsync();

            _validatingTourFile = false;
        }
    }
}

using HuettenZeiten.Data.Models;
using Huettenzeiten.Web.Services;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using MudBlazor;
using System.Text.Json;

namespace Huettenzeiten.Web.Pages;

public partial class Configuration(
    IConfigurationStorage configurationStorage,
    IJSRuntime jsRuntime,
    IDialogService dialogService,
    ISnackbar snackbar,
    ILogger<Configuration> logger)
{
    private const long MaxTourFileSize = 5 * 1024 * 1024;
    private readonly List<Tour> _tours = new();
    private MudFileUpload<IBrowserFile>? _tourFileUpload;
    private bool _validatingTourFile;
    private bool _addingHut;
    private string? _tourFileMessage;
    private Severity _tourFileSeverity;

    protected override async Task OnInitializedAsync()
    {
        await LoadTours();
    }

    private async Task LoadTours()
    {
        var tours = await configurationStorage.LoadTours();
        _tours.Clear();
        _tours.AddRange(tours);
    }

    private async Task AddTourAsync()
    {
        var options = new DialogOptions
        {
            CloseButton = true,
            MaxWidth = MaxWidth.Small,
            FullWidth = true
        };
        var dialog = await dialogService.ShowAsync<AddTourDialog>("Neue Tour hinzufügen", options);
        var result = await dialog.Result;
        if (result is { Canceled: false, Data: string name })
        {
            await configurationStorage.AddTour(name);
            await LoadTours();
        }
    }

    private async Task RenameTourAsync(Tour tour)
    {
        var parameters = new DialogParameters<AddTourDialog>
        {
            { x => x.InitialName, tour.Name },
            { x => x.SubmitText, "Umbenennen" }
        };
        var options = new DialogOptions
        {
            CloseButton = true,
            MaxWidth = MaxWidth.Small,
            FullWidth = true
        };
        var dialog = await dialogService.ShowAsync<AddTourDialog>("Tour umbenennen", parameters, options);
        var result = await dialog.Result;
        if (result is not { Canceled: false, Data: string name })
        {
            return;
        }

        try
        {
            await configurationStorage.RenameTour(tour.Id, name);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or ArgumentException)
        {
            logger.LogError(ex, "Failed to rename tour {TourId}", tour.Id);
            snackbar.Add("Die Tour konnte nicht umbenannt werden.", Severity.Error);
            return;
        }

        try
        {
            await LoadTours();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            logger.LogError(ex, "Failed to reload tours after renaming tour {TourId}", tour.Id);
            snackbar.Add("Die Tour wurde umbenannt, aber die Tourenliste konnte nicht aktualisiert werden.", Severity.Error);
        }
    }

    private async Task DeleteTourAsync(Tour tour)
    {
        var confirmed = await dialogService.ShowMessageBoxAsync(
            "Tour löschen",
            $"Möchten Sie die Tour '{tour.Name}' wirklich löschen?",
            yesText: "Löschen",
            cancelText: "Abbrechen");

        if (confirmed is not true)
        {
            return;
        }

        await configurationStorage.RemoveTour(tour.Id);
        await LoadTours();
    }

    private async Task DeleteHutAsync(Tour tour, Hut hut)
    {
        var confirmed = await dialogService.ShowMessageBoxAsync(
            "Hütte löschen",
            $"Möchten Sie die Hütte '{hut.Name}' aus der Tour '{tour.Name}' entfernen?",
            yesText: "Löschen",
            cancelText: "Abbrechen");

        if (confirmed is not true)
        {
            return;
        }

        try
        {
            await configurationStorage.RemoveHut(tour.Id, hut.Id, hut.Name);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
        {
            logger.LogError(ex, "Failed to remove hut {HutId} from tour {TourId}", hut.Id, tour.Id);
            snackbar.Add("Die Hütte konnte nicht aus der Tour entfernt werden.", Severity.Error);
            return;
        }

        try
        {
            await LoadTours();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            logger.LogError(ex, "Failed to reload tours after removing hut {HutId} from tour {TourId}", hut.Id, tour.Id);
            snackbar.Add("Die Hütte wurde entfernt, aber die Tourenliste konnte nicht aktualisiert werden.", Severity.Error);
        }
    }

    private async Task AddHutAsync(Tour tour)
    {
        if (_addingHut)
        {
            return;
        }

        _addingHut = true;
        try
        {
            var options = new DialogOptions
            {
                CloseButton = true,
                MaxWidth = MaxWidth.Small,
                FullWidth = true
            };
            var dialog = await dialogService.ShowAsync<AddHutDialog>("Hütte hinzufügen", options);
            var result = await dialog.Result;
            if (result is not { Canceled: false, Data: int hutId })
            {
                return;
            }

            string? hutName;
            try
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
                hutName = await jsRuntime.InvokeAsync<string?>("hutInfo.getName", timeout.Token, hutId);
            }
            catch (Exception ex) when (ex is JSException or OperationCanceledException)
            {
                logger.LogError(ex, "Failed to retrieve the name for hut ID {HutId}", hutId);
                snackbar.Add($"Der Name für die Hütte mit der ID {hutId} konnte nicht abgerufen werden.", Severity.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(hutName))
            {
                logger.LogError("The name returned for hut ID {HutId} was empty", hutId);
                snackbar.Add($"Der Name für die Hütte mit der ID {hutId} konnte nicht abgerufen werden.", Severity.Error);
                return;
            }

            await configurationStorage.AddHut(tour.Id, hutId, hutName);
            await LoadTours();
        }
        finally
        {
            _addingHut = false;
        }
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
                    tour.Huts.Any(hut => hut is null || hut.Name is null)) ||
                tours.Select(tour => tour.Id).Distinct().Count() != tours.Length)
            {
                _tourFileMessage = "Die Datei enthält kein gültiges Touren-Array.";
                return;
            }

            try
            {
                await configurationStorage.SaveTours(tours);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                logger.LogError(ex, "Failed to save imported tours");
                _tourFileMessage = "Die Touren konnten nicht im konfigurierten Speicherverzeichnis gespeichert werden.";
                return;
            }

            _tourFileSeverity = Severity.Success;
            _tourFileMessage = $"{tours.Length} Tour(en) wurden im konfigurierten Speicherverzeichnis gespeichert.";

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

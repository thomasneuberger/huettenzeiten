using System.Collections.Concurrent;
using HuettenZeiten.Data;
using Huettenzeiten.Web.Services;
using HuettenZeiten.Data.Models;

namespace Huettenzeiten.Web.Pages;

public partial class Home(IConfigurationStorage configurationStorage, IHutService hutService)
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

    private async Task LoadTourUsages(Tour tour)
    {
        foreach (var hut in tour.Huts)
        {
            var hutUsages = await hutService.GetUsages(hut).ConfigureAwait(false);
            _hutUsages[hut.Id] = hutUsages;
        }
    }
}

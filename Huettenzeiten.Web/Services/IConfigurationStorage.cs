using HuettenZeiten.Data.Models;

namespace Huettenzeiten.Web.Services;

public interface IConfigurationStorage
{
    Task SaveTours(IReadOnlyList<Tour> tours);

    Task<IReadOnlyList<Tour>> LoadTours();

    Task AddTour(string name);

    Task RenameTour(int tourId, string name);

    Task RemoveTour(int tourId);

    Task AddHut(int tourId, int hutId, string hutName);

    Task RemoveHut(int tourId, int hutId, string hutName);
}

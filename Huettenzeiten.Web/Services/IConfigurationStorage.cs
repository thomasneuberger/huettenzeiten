using HuettenZeiten.Data.Models;

namespace Huettenzeiten.Web.Services;

public interface IConfigurationStorage
{
    Task SaveTours(IReadOnlyList<Tour> tours);

    Task<IReadOnlyList<Tour>> LoadTours();
}

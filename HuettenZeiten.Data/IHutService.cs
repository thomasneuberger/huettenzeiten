using HuettenZeiten.Data.Models;

namespace HuettenZeiten.Data;

/// <remarks>
/// This service should never be called in a UI. It is intended to be used by the API endpoints only, which are called by the UI.
/// </remarks>
public interface IHutService
{
    Task<string?> GetHutName(int hutId);

    Task<IReadOnlyList<HutUsage>> GetUsages(Hut hut);
}

using System.Globalization;
using Microsoft.JSInterop;

namespace Huettenzeiten.Web.Layout;

public partial class MainLayout
{
    private bool _cultureApplied;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (!firstRender || _cultureApplied)
        {
            return;
        }

        try
        {
            var cultureName = await JSRuntime.InvokeAsync<string>("clientCulture.getCulture");
            if (string.IsNullOrWhiteSpace(cultureName))
            {
                ApplyInvariantCulture();
                return;
            }

            try
            {
                var culture = CultureInfo.GetCultureInfo(cultureName);
                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = culture;
                _cultureApplied = true;
                StateHasChanged();
            }
            catch (CultureNotFoundException)
            {
                ApplyInvariantCulture();
            }
        }
        catch (JSException)
        {
            ApplyInvariantCulture();
        }
    }

    private void ApplyInvariantCulture()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        _cultureApplied = true;
        StateHasChanged();
    }
}

using HuettenZeiten.Data;
using HuettenZeiten.Data.Models;
using HuettenZeiten.Data.Services;
using Huettenzeiten.Web;
using Huettenzeiten.Web.Models;
using Huettenzeiten.Web.Services;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables();

builder.Services.Configure<ConfigurationSettings>(builder.Configuration.GetSection("Configuration"));
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddScoped<IHutService, HutReservation>();
builder.Services.AddScoped<IConfigurationStorage, ConfigurationStorage>();
builder.Services.AddMudServices();

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/huts/{id:int}/usages", async (int id, IHutService hutService) =>
    await hutService.GetUsages(new Hut { Id = id, Name = $"#{id}" }));
app.MapGet("/huts/{id:int}/name", async (int id, IHutService hutService) =>
{
    if (id <= 0)
    {
        return Results.BadRequest("The hut ID must be positive.");
    }

    var name = await hutService.GetHutName(id);
    return string.IsNullOrWhiteSpace(name)
        ? Results.Problem("The hut name could not be retrieved.", statusCode: StatusCodes.Status502BadGateway)
        : Results.Ok(name);
});
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

await app.RunAsync();

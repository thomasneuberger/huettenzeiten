using HuettenZeiten.Data;
using HuettenZeiten.Data.Services;
using Huettenzeiten.Web;
using Huettenzeiten.Web.Services;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddScoped<IHutService, HutReservation>();
builder.Services.AddScoped<IConfigurationStorage, ConfigurationStorage>();
builder.Services.AddMudServices();

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

await app.RunAsync();

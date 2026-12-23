using HuettenZeiten.Data;
using HuettenZeiten.Data.Services;
using Huettenzeiten.Web;
using Huettenzeiten.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<IHutService, HutReservation>();
builder.Services.AddScoped<IConfigurationStorage, ConfigurationStorage>();
builder.Services.AddMudServices();

await builder.Build().RunAsync();

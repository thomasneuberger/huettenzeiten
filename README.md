# huettenzeiten

The web project is a Blazor interactive server application. Run it with the .NET
10 SDK using `dotnet run --project Huettenzeiten.Web`. It requires an ASP.NET
Core host and an active connection for interactive use; offline use is not
supported. MudBlazor services, providers, styles, and scripts are shared.

On the configuration page, Import validates a JSON array of tours (up to 5 MiB)
and replaces the tours stored in the browser's localStorage under
`huettenzeiten.tours`. Invalid files leave the saved tours unchanged. Existing
browser-stored tours remain available after the migration.
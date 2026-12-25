# huettenzeiten

The web project is a Blazor interactive server application. Run it with the .NET
10 SDK using `dotnet run --project Huettenzeiten.Web`. It requires an ASP.NET
Core host and an active connection for interactive use; offline use is not
supported. MudBlazor services, providers, styles, and scripts are shared.

`GET /huts/{id}/usages` returns a JSON array of usage entries for the given
numeric hut ID. Each entry contains `isOpen`, `date`, and `freeBeds`.
The home page calls this endpoint from the browser to retrieve current data
from the hut reservation service. `GET /huts/{id}/name` returns the hut name as
a JSON string for a positive numeric ID, or an error if lookup fails.

On the configuration page, Import validates a JSON array of tours (up to 5 MiB)
and replaces the tours stored in the configured storage directory. Invalid files
leave the saved tours unchanged. Tours can be renamed using the configuration page;
renaming preserves their huts. To add a hut to a tour, enter its positive numeric
ID; the app retrieves its name from the hut reservation service before saving it.

Run `docker compose up` to pull the latest image and start the web app at
`http://localhost:45678`. Compose pulls the image even when it is already cached.
The `configuration` named volume persists the storage directory across container
recreations. Its container path is passed through `Configuration__StorageDirectory`.

The web container is published to GitHub Container Registry on pushes to `main`
and can also be published manually from GitHub Actions. Its image is
`ghcr.io/thomasneuberger/huettenzeiten-web`, tagged with `latest` and the full
commit SHA. Both tags support Linux AMD64 and ARM64. Pulling it requires
authentication while the package is private.

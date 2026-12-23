# huettenzeiten

The Blazor WebAssembly app configures MudBlazor globally. Pages can use MudBlazor
components directly; its services, providers, styles, and scripts are shared.

On the configuration page, Import validates a JSON array of tours (up to 5 MiB)
and replaces the tours stored in the browser's localStorage under
`huettenzeiten.tours`. Invalid files leave the saved tours unchanged.
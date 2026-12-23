window.clientCulture = {
    getCulture: () => navigator.languages?.[0] ?? navigator.language ?? ""
};

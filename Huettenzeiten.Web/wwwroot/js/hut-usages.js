window.hutUsages = {
    get: async id => {
        const response = await fetch(new URL(`huts/${id}/usages`, document.baseURI));
        if (!response.ok) {
            throw new Error(`Failed to load hut usages (HTTP ${response.status}).`);
        }

        return await response.blob();
    }
};

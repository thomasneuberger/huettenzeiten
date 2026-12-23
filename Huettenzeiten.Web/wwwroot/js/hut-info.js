window.hutInfo = {
    getName: async id => {
        const response = await fetch(new URL(`huts/${id}/name`, document.baseURI));
        if (!response.ok) {
            throw new Error(`Failed to load hut name (HTTP ${response.status}).`);
        }

        return await response.json();
    }
};

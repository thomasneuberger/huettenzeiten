window.configurationStorage = {
    getToursStream: key => {
        const json = localStorage.getItem(key);
        return new Blob([json === null || json.trim() === '' ? '[]' : json], { type: 'application/json' });
    }
};

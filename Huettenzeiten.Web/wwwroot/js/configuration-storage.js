window.configurationStorage = {
    getToursStream: key => {
        const json = localStorage.getItem(key);
        return new Blob([json === null || json.trim() === '' ? '[]' : json], { type: 'application/json' });
    },
    downloadTours: (filename, json) => {
        const blob = new Blob([json], { type: 'application/json' });
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = filename;
        document.body.appendChild(link);
        link.click();
        link.remove();
        URL.revokeObjectURL(url);
    }
};

let pendingCatalogSearch = "";

export function setCatalogSearchIntent(term) {
    pendingCatalogSearch = (term || "").trim();
}

export function consumeCatalogSearchIntent() {
    const term = pendingCatalogSearch;
    pendingCatalogSearch = "";
    return term;
}

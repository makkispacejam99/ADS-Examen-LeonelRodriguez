export function getRestockDocumentName(restock) {
    return `Solicitud-reposicion-${String(restock.id).padStart(4, "0")}.pdf`;
}

import { apiRequest } from "./apiClient";

export function createSale(body) {
    return apiRequest("/api/Billing/sales", { method: "POST", body });
}

export function getSale(id) {
    return apiRequest(`/api/Billing/sales/${id}`);
}

export function getSalesHistory({ status, paymentMethod, fromDate, toDate, search, stylistId, type } = {}) {
    return apiRequest("/api/Billing/sales", {
        query: { status, paymentMethod, fromDate, toDate, search, stylistId, type }
    });
}

export function getProducts() {
    return apiRequest("/api/Stock/products", { query: { onlyActive: true } });
}

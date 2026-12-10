import { apiRequest } from "./apiClient";

export function getProducts() {
    return apiRequest("/api/Stock/products");
}

export function getLowStockProducts() {
    return apiRequest("/api/Stock/products/low-stock");
}

export function createProduct(body) {
    return apiRequest("/api/Stock/products", { method: "POST", body });
}

export function updateProduct(id, body) {
    return apiRequest(`/api/Stock/products/${id}`, { method: "PUT", body });
}

export function adjustStock(id, body) {
    return apiRequest(`/api/Stock/products/${id}/adjust-stock`, { method: "POST", body });
}

export function getSuppliers(onlyActive) {
    return apiRequest("/api/Stock/suppliers", { query: { onlyActive } });
}

export function createSupplier(body) {
    return apiRequest("/api/Stock/suppliers", { method: "POST", body });
}

export function updateSupplier(id, body) {
    return apiRequest(`/api/Stock/suppliers/${id}`, { method: "PUT", body });
}

export function getRestocks(status) {
    return apiRequest("/api/Stock/restocks", { query: { status } });
}

export function createRestock(body) {
    return apiRequest("/api/Stock/restocks", { method: "POST", body });
}

export function receiveRestock(id) {
    return apiRequest(`/api/Stock/restocks/${id}/receive`, { method: "POST" });
}

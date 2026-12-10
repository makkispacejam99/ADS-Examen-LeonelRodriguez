import { apiRequest } from "./apiClient";

export function getClients(search) {
    return apiRequest("/api/Clients", { query: { search } });
}

export function createClient(body) {
    return apiRequest("/api/Clients", { method: "POST", body });
}

export function updateClient(id, body) {
    return apiRequest(`/api/Clients/${id}`, { method: "PUT", body });
}

export function deleteClient(id) {
    return apiRequest(`/api/Clients/${id}`, { method: "DELETE" });
}

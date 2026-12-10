import { apiRequest } from "./apiClient";

export function getUsers() {
    return apiRequest("/api/Users");
}

export function createUser(body) {
    return apiRequest("/api/Users", { method: "POST", body });
}

export function updateUser(id, body) {
    return apiRequest(`/api/Users/${id}`, { method: "PUT", body });
}

export function deleteUser(id, password) {
    return apiRequest(`/api/Users/${id}`, { method: "DELETE", body: { password } });
}

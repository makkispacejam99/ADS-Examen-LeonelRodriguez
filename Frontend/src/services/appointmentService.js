import { apiRequest } from "./apiClient";

export function getAppointments({ date, stylistId, clientId } = {}) {
    return apiRequest("/api/Appointments", {
        query: { date, stylistId, clientId }
    });
}

export function createAppointment(body) {
    return apiRequest("/api/Appointments", { method: "POST", body });
}

export function updateAppointmentStatus(id, status) {
    return apiRequest(`/api/Appointments/${id}/status`, {
        method: "PATCH",
        body: { status }
    });
}

export function cancelAppointment(id, body) {
    return apiRequest(`/api/Billing/appointments/${id}/cancel`, {
        method: "POST",
        body
    });
}

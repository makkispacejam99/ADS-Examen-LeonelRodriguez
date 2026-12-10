import { apiRequest } from "./apiClient";

let servicesPromise = null;

export function getCategories(search) {
    return apiRequest("/api/Categories", { query: { search } });
}

export function createCategory(body) {
    return apiRequest("/api/Categories", { method: "POST", body });
}

export function updateCategory(id, body) {
    return apiRequest(`/api/Categories/${id}`, { method: "PUT", body });
}

export function deleteCategory(id) {
    return apiRequest(`/api/Categories/${id}`, { method: "DELETE" });
}

export function getServices(options = {}) {
    return apiRequest("/api/Services", {
        query: {
            search: options.search,
            categoryId: options.categoryId
        }
    });
}

export function createService(body) {
    clearServiceSuggestionsCache();
    return apiRequest("/api/Services", { method: "POST", body });
}

export function updateService(id, body) {
    clearServiceSuggestionsCache();
    return apiRequest(`/api/Services/${id}`, { method: "PUT", body });
}

export function deleteService(id) {
    clearServiceSuggestionsCache();
    return apiRequest(`/api/Services/${id}`, { method: "DELETE" });
}

export function getStylists(search) {
    return apiRequest("/api/Stylists", { query: { search } });
}

export function createStylist(body) {
    return apiRequest("/api/Stylists", { method: "POST", body });
}

export function updateStylist(id, body) {
    return apiRequest(`/api/Stylists/${id}`, { method: "PUT", body });
}

export function deleteStylist(id) {
    return apiRequest(`/api/Stylists/${id}`, { method: "DELETE" });
}

export function getSchedules(stylistId) {
    return apiRequest("/api/Schedules", { query: { stylistId } });
}

export function createSchedule(body) {
    return apiRequest("/api/Schedules", { method: "POST", body });
}

export function updateSchedule(id, body) {
    return apiRequest(`/api/Schedules/${id}`, { method: "PUT", body });
}

export function deleteSchedule(id) {
    return apiRequest(`/api/Schedules/${id}`, { method: "DELETE" });
}

function loadServiceNames() {
    if (!servicesPromise) {
        servicesPromise = getServices()
            .then((services) =>
                services
                    .filter((service) => service.isActive !== false)
                    .map((service) => ({
                        id: service.id,
                        name: service.name,
                        group: service.categoryName || ""
                    }))
            )
            .catch((error) => {
                servicesPromise = null;
                throw error;
            });
    }

    return servicesPromise;
}

export async function findServiceSuggestions(term, limit = 6) {
    const cleanTerm = (term || "").trim().toLowerCase();

    if (cleanTerm.length < 2) {
        return [];
    }

    const services = await loadServiceNames();

    return services
        .filter((service) => service.name.toLowerCase().includes(cleanTerm))
        .slice(0, limit);
}

export function clearServiceSuggestionsCache() {
    servicesPromise = null;
}

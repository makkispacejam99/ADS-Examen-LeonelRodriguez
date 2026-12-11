const API_BASE_URL = (import.meta.env.VITE_API_URL || "").replace(/\/$/, "");

let authToken = null;
let unauthorizedHandler = null;

export class ApiError extends Error {
    constructor(message, status) {
        super(message);
        this.name = "ApiError";
        this.status = status;
    }
}

export function setAuthToken(token) {
    authToken = token || null;
}

export function setUnauthorizedHandler(handler) {
    unauthorizedHandler = handler;
}

async function readPayload(response) {
    const text = await response.text();
    if (!text) {
        return null;
    }

    try {
        return JSON.parse(text);
    } catch {
        return null;
    }
}

function resolveErrorMessage(status, payload) {
    if (payload?.message) {
        return payload.message;
    }

    if (status === 401) {
        return "Tu sesión expiró. Iniciá sesión de nuevo.";
    }

    if (status === 403) {
        return "Tu rol no tiene permiso para esta acción.";
    }

    if (status === 429) {
        return "Demasiados intentos. Esperá un minuto e intentá otra vez.";
    }

    return "No se pudo completar la solicitud. Intentá de nuevo.";
}

export async function apiRequest(path, { method = "GET", body, query } = {}) {
    const url = new URL(`${API_BASE_URL}${path.startsWith("/") ? path : `/${path}`}`, window.location.origin);

    Object.entries(query || {}).forEach(([key, value]) => {
        if (value !== undefined && value !== null && value !== "") {
            url.searchParams.set(key, value);
        }
    });

    const headers = { Accept: "application/json" };
    if (body) {
        headers["Content-Type"] = "application/json";
    }
    if (authToken) {
        headers.Authorization = `Bearer ${authToken}`;
    }

    let response;
    try {
        response = await fetch(url, {
            method,
            headers,
            body: body ? JSON.stringify(body) : undefined
        });
    } catch {
        throw new ApiError("No se pudo conectar con el servidor. Verificá que la API esté en ejecución.", 0);
    }

    if (response.status === 401 && unauthorizedHandler) {
        unauthorizedHandler();
    }

    const payload = await readPayload(response);
    if (!response.ok) {
        throw new ApiError(resolveErrorMessage(response.status, payload), response.status);
    }

    return payload;
}

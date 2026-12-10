import { apiRequest, setAuthToken } from "./apiClient";

const SESSION_STORAGE_KEY = "salon_pos_session";
const THEME_STORAGE_KEY = "salon_pos_theme";
const IDLE_LIMIT_MS = 30 * 60 * 1000;

const ROLE_DEFINITIONS = {
    Administrador: {
        label: "Administrador",
        sections: ["dashboard", "agenda", "pos", "catalogos", "inventario", "gestion"],
        canSeeRevenue: true,
        canSeeStock: true
    },
    Gerente: {
        label: "Gerente",
        sections: ["dashboard", "agenda", "pos", "catalogos", "inventario", "gestion"],
        canSeeRevenue: true,
        canSeeStock: true
    },
    Recepcion: {
        label: "Recepción",
        sections: ["agenda", "pos", "catalogos"],
        canSeeRevenue: true,
        canSeeStock: false
    },
    Estilista: {
        label: "Estilista",
        sections: ["agenda", "catalogos", "horarios"],
        canSeeRevenue: false,
        canSeeStock: false
    }
};

function buildSession(response) {
    return {
        token: response.token,
        expiresAt: response.expiresAt,
        user: {
            id: response.user.id,
            name: response.user.fullName,
            email: response.user.email,
            role: response.user.role,
            stylistId: response.user.stylistId ?? null,
            photoUrl: response.user.photoUrl ?? null
        }
    };
}

function storeSession(session) {
    sessionStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify({ ...session, lastActivityAt: Date.now() }));
    setAuthToken(session.token);
}

function readStoredSession() {
    const raw = sessionStorage.getItem(SESSION_STORAGE_KEY);

    if (!raw) {
        return null;
    }

    try {
        return JSON.parse(raw);
    } catch {
        clearStoredSession();
        return null;
    }
}

function isSessionExpired(session) {
    const tokenExpired = Boolean(session?.expiresAt) && new Date(session.expiresAt).getTime() <= Date.now();
    const idleExpired = !session?.lastActivityAt || Date.now() - session.lastActivityAt > IDLE_LIMIT_MS;

    return tokenExpired || idleExpired;
}

export async function loginWithCredentials(email, password) {
    const cleanEmail = (email || "").trim();
    const cleanPass = (password || "").trim();

    if (!cleanEmail || !cleanPass) {
        return {
            ok: false,
            message: "Por favor completá tu correo y contraseña."
        };
    }

    try {
        const response = await apiRequest("/api/Auth/login", {
            method: "POST",
            body: { email: cleanEmail, password: cleanPass }
        });

        const session = buildSession(response);
        storeSession(session);
        return { ok: true, session };
    } catch (error) {
        return {
            ok: false,
            message: error.message
        };
    }
}

export function getStoredSession() {
    const parsed = readStoredSession();

    if (!parsed?.token || !parsed?.user?.role || !ROLE_DEFINITIONS[parsed.user.role] || isSessionExpired(parsed)) {
        clearStoredSession();
        return null;
    }

    setAuthToken(parsed.token);
    return parsed;
}

export function touchSession() {
    const parsed = readStoredSession();

    if (!parsed?.token) {
        return;
    }

    parsed.lastActivityAt = Date.now();
    sessionStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(parsed));
}

export function hasSessionExpiredByIdleTime() {
    const parsed = readStoredSession();

    return parsed ? isSessionExpired(parsed) : false;
}

export function clearStoredSession() {
    sessionStorage.removeItem(SESSION_STORAGE_KEY);
    localStorage.removeItem(SESSION_STORAGE_KEY);
    setAuthToken(null);
}

export function getAllowedSections(role) {
    return ROLE_DEFINITIONS[role]?.sections ?? [];
}

export function getRoleLabel(role) {
    return ROLE_DEFINITIONS[role]?.label ?? role;
}

export function canAccessSection(role, sectionId) {
    return getAllowedSections(role).includes(sectionId);
}

export function canSeeRevenue(role) {
    return ROLE_DEFINITIONS[role]?.canSeeRevenue ?? false;
}

export function canSeeStock(role) {
    return ROLE_DEFINITIONS[role]?.canSeeStock ?? false;
}

export function canManageCatalogs(role) {
    return role === "Administrador" || role === "Gerente";
}

export function canManageInventory(role) {
    return role === "Administrador" || role === "Gerente";
}

export function canManageTeam(role) {
    return role === "Administrador" || role === "Gerente";
}

export function canManageUsers(role) {
    return role === "Administrador";
}

export function canManageClients(role) {
    return role === "Administrador" || role === "Gerente" || role === "Recepcion";
}

export function canManageAgenda(role) {
    return canManageClients(role) || role === "Estilista";
}

export function getStoredTheme() {
    return localStorage.getItem(THEME_STORAGE_KEY) === "dark" ? "dark" : "light";
}

export function setStoredTheme(theme) {
    const normalized = theme === "dark" ? "dark" : "light";
    localStorage.setItem(THEME_STORAGE_KEY, normalized);
    document.documentElement.setAttribute("data-theme", normalized);
}

const SESSION_STORAGE_KEY = "salon_pos_session";
const THEME_STORAGE_KEY = "salon_pos_theme";

const ROLE_DEFINITIONS = {
    Administrador: {
        label: "Administrador",
        sections: ["dashboard", "agenda", "pos", "catalogos"]
    },
    Recepcion: {
        label: "Recepción",
        sections: ["agenda", "pos", "catalogos"]
    },
    Estilista: {
        label: "Estilista",
        sections: ["agenda"]
    }
};

const DEMO_USERS = [
    {
        username: "admin",
        password: "123",
        name: "Carlos Rivera",
        role: "Administrador"
    },
    {
        username: "recepcion",
        password: "123",
        name: "María López",
        role: "Recepcion"
    },
    {
        username: "estilista",
        password: "123",
        name: "Yesenia Orellana",
        role: "Estilista"
    }
];

function createToken(user) {
    const payload = btoa(
        JSON.stringify({
            sub: user.username,
            role: user.role,
            exp: Date.now() + 8 * 60 * 60 * 1000
        })
    );
    return `local.${payload}.salonpos`;
}

export function loginWithCredentials(username, password) {
    const cleanUser = (username || "").trim().toLowerCase();
    const cleanPass = (password || "").trim();

    if (!cleanUser || !cleanPass) {
        return {
            ok: false,
            message: "Por favor completá tu usuario y contraseña."
        };
    }

    const matched = DEMO_USERS.find(
        (item) => item.username === cleanUser && item.password === cleanPass
    );

    if (!matched) {
        return {
            ok: false,
            message: "Usuario o contraseña incorrectos. Verificá tus datos e intentá de nuevo."
        };
    }

    const session = {
        token: createToken(matched),
        user: {
            username: matched.username,
            name: matched.name,
            role: matched.role
        }
    };

    localStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(session));

    return {
        ok: true,
        session
    };
}

export function getStoredSession() {
    const raw = localStorage.getItem(SESSION_STORAGE_KEY);
    if (!raw) {
        return null;
    }

    try {
        const parsed = JSON.parse(raw);
        if (!parsed?.token || !parsed?.user?.role || !ROLE_DEFINITIONS[parsed.user.role]) {
            localStorage.removeItem(SESSION_STORAGE_KEY);
            return null;
        }
        return parsed;
    } catch {
        localStorage.removeItem(SESSION_STORAGE_KEY);
        return null;
    }
}

export function clearStoredSession() {
    localStorage.removeItem(SESSION_STORAGE_KEY);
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

export function getStoredTheme() {
    return localStorage.getItem(THEME_STORAGE_KEY) === "dark" ? "dark" : "light";
}

export function setStoredTheme(theme) {
    const normalized = theme === "dark" ? "dark" : "light";
    localStorage.setItem(THEME_STORAGE_KEY, normalized);
    document.documentElement.setAttribute("data-theme", normalized);
}

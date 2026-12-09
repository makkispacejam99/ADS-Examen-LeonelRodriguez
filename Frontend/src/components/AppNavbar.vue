<script setup>
import { computed, onMounted, onUnmounted, ref } from "vue";
import { getRoleLabel } from "../services/authService";

const props = defineProps({
    user: {
        type: Object,
        required: true
    },
    allowedSections: {
        type: Array,
        required: true
    },
    activeSection: {
        type: String,
        required: true
    },
    theme: {
        type: String,
        required: true
    }
});

const emit = defineEmits(["select-section", "toggle-theme", "logout"]);

const SECTION_CATALOG = [
    { id: "dashboard", label: "Dashboard", icon: "grid_view" },
    { id: "agenda", label: "Agenda", icon: "calendar_month" },
    { id: "pos", label: "Cobro POS", icon: "point_of_sale" },
    { id: "catalogos", label: "Catálogos", icon: "inventory_2" }
];

const visibleNavItems = computed(() =>
    SECTION_CATALOG.filter((item) => props.allowedSections.includes(item.id))
);

const roleLabel = computed(() => getRoleLabel(props.user.role));
const isDark = computed(() => props.theme === "dark");

const now = ref(new Date());
let clockTimerId = null;

const hondurasTime = computed(() =>
    new Intl.DateTimeFormat("es-HN", {
        timeZone: "America/Tegucigalpa",
        hour: "numeric",
        minute: "2-digit",
        hour12: true
    }).format(now.value)
);

onMounted(() => {
    clockTimerId = window.setInterval(() => {
        now.value = new Date();
    }, 30000);
});

onUnmounted(() => {
    if (clockTimerId !== null) {
        window.clearInterval(clockTimerId);
    }
});
</script>

<template>
    <header class="topbar">
        <div class="topbar__side topbar__side--start">
            <div class="topbar__clock" title="Hora de Honduras">
                <span class="material-symbols-rounded" aria-hidden="true">schedule</span>
                <time class="topbar__clock-time">{{ hondurasTime }}</time>
            </div>
        </div>

        <nav class="glass-nav" aria-label="Secciones principales">
            <button v-for="item in visibleNavItems"
                    :key="item.id"
                    type="button"
                    class="nav-pill"
                    :class="{ 'nav-pill--active': props.activeSection === item.id }"
                    :aria-current="props.activeSection === item.id ? 'page' : undefined"
                    :title="item.label"
                    @click="emit('select-section', item.id)">
                <span class="material-symbols-rounded" aria-hidden="true">{{ item.icon }}</span>
                <span class="nav-pill__label">{{ item.label }}</span>
            </button>
        </nav>

        <div class="topbar__side topbar__side--end">
            <div class="user-card" title="Perfil en sesión">
                <span class="user-avatar" aria-hidden="true">
                    <span class="material-symbols-rounded">person</span>
                </span>
                <div class="user-card__text">
                    <span class="user-card__name">{{ props.user.name }}</span>
                    <span class="user-card__role">{{ roleLabel }}</span>
                </div>
            </div>

            <div class="topbar__actions">
                <button type="button"
                        class="action-btn"
                        :aria-label="isDark ? 'Activar modo claro' : 'Activar modo oscuro'"
                        :title="isDark ? 'Modo claro' : 'Modo oscuro'"
                        @click="emit('toggle-theme')">
                    <span class="material-symbols-rounded" aria-hidden="true">
                        {{ isDark ? "light_mode" : "dark_mode" }}
                    </span>
                </button>

                <button type="button"
                        class="action-btn action-btn--exit"
                        aria-label="Cerrar sesión"
                        title="Cerrar sesión"
                        @click="emit('logout')">
                    <span class="material-symbols-rounded" aria-hidden="true">logout</span>
                </button>
            </div>
        </div>
    </header>
</template>

<style scoped>
    .topbar {
        display: grid;
        grid-template-columns: minmax(0, 1fr) auto minmax(0, 1fr);
        align-items: center;
        gap: 1rem;
        margin-bottom: 1.1rem;
    }

    .topbar__side--start,
    .topbar__side--end {
        display: flex;
        align-items: center;
        gap: 0.6rem;
        min-width: 0;
    }

    .topbar__side--start {
        justify-content: flex-start;
    }

    .topbar__side--end {
        justify-content: flex-end;
    }

    .topbar__clock {
        display: inline-flex;
        align-items: center;
        gap: 0.5rem;
        flex-shrink: 0;
        padding: 0.42rem 0.95rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-pill);
        background-color: var(--glass-bg);
        box-shadow: var(--card-shadow);
        color: var(--text-primary);
        font-variant-numeric: tabular-nums;
        backdrop-filter: blur(14px) saturate(150%);
        -webkit-backdrop-filter: blur(14px) saturate(150%);
    }

    .topbar__clock .material-symbols-rounded {
        font-size: 22px;
        color: var(--accent-secondary);
    }

    .topbar__clock-time {
        font-family: var(--font-display);
        font-style: italic;
        font-size: clamp(1.3rem, 1.8vw, 1.6rem);
        font-weight: 600;
        line-height: 1;
        white-space: nowrap;
    }

    .glass-nav {
        display: flex;
        align-items: center;
        justify-content: center;
        gap: 0.3rem;
        max-width: 100%;
        padding: 0.35rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-pill);
        background-color: var(--glass-bg);
        box-shadow: var(--glass-shadow);
        backdrop-filter: blur(18px) saturate(160%);
        -webkit-backdrop-filter: blur(18px) saturate(160%);
        justify-self: center;
    }

    .nav-pill {
        display: inline-flex;
        align-items: center;
        gap: 0.4rem;
        padding: 0.55rem 1rem;
        border: none;
        border-radius: var(--radius-pill);
        background-color: transparent;
        color: var(--text-secondary);
        font-family: var(--font-sans);
        font-size: 0.86rem;
        font-weight: 600;
        white-space: nowrap;
        cursor: pointer;
        transition: background-color 0.16s ease, color 0.16s ease;
    }

    .nav-pill:hover {
        background-color: var(--nav-hover-bg);
        color: var(--nav-hover-text);
    }

    .nav-pill--active,
    .nav-pill--active:hover {
        background-color: var(--nav-active-bg);
        color: var(--nav-active-text);
        box-shadow: 0 8px 18px color-mix(in srgb, var(--accent-primary) 38%, transparent);
    }

    .user-card {
        display: inline-flex;
        align-items: center;
        gap: 0.6rem;
        max-width: 260px;
        min-width: 0;
        padding: 0.35rem 0.95rem 0.35rem 0.4rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-pill);
        background-color: var(--glass-bg);
        box-shadow: var(--card-shadow);
        backdrop-filter: blur(16px) saturate(150%);
        -webkit-backdrop-filter: blur(16px) saturate(150%);
    }

    .user-avatar {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 34px;
        height: 34px;
        flex-shrink: 0;
        border-radius: var(--radius-pill);
        background: var(--kpi-accent-bg);
        color: var(--kpi-accent-text);
    }

    .user-card__text {
        display: flex;
        flex-direction: column;
        min-width: 0;
        line-height: 1.2;
    }

    .user-card__name,
    .user-card__role {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    .user-card__name {
        font-family: var(--font-display);
        font-style: italic;
        font-size: 0.95rem;
        font-weight: 600;
        letter-spacing: -0.01em;
        line-height: 1.15;
    }

    .user-card__role {
        font-family: var(--font-sans);
        font-size: 0.74rem;
        font-weight: 500;
        color: var(--text-secondary);
    }

    .topbar__actions {
        display: inline-flex;
        align-items: center;
        gap: 0.4rem;
        flex-shrink: 0;
    }

    .action-btn {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 40px;
        height: 40px;
        padding: 0;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-pill);
        background-color: var(--glass-bg);
        color: var(--text-primary);
        cursor: pointer;
        transition: background-color 0.16s ease, color 0.16s ease, border-color 0.16s ease;
    }

    .action-btn:hover {
        background-color: var(--bg-elevated);
    }

    .action-btn--exit {
        border-color: transparent;
        background-color: var(--accent-primary);
        color: var(--on-accent);
    }

    .action-btn--exit:hover {
        background-color: var(--accent-secondary);
        color: var(--on-accent);
    }

    @media (max-width: 1380px) {
        .topbar {
            grid-template-columns: minmax(0, 1fr) auto;
            grid-template-areas:
                "start end"
                "nav nav";
            row-gap: 0.7rem;
            margin-bottom: 1rem;
        }

        .topbar__side--start {
            grid-area: start;
        }

        .topbar__side--end {
            grid-area: end;
        }

        .glass-nav {
            grid-area: nav;
            justify-self: center;
        }

        .user-card {
            max-width: 300px;
        }
    }

    @media (max-width: 768px) {
        .topbar {
            display: flex;
            justify-content: flex-end;
            margin-bottom: 1rem;
        }

        .topbar__side--start {
            display: none;
        }

        .topbar__side--end {
            justify-content: space-between;
            width: 100%;
            gap: 0.5rem;
        }

        .topbar__clock {
            display: none;
        }

        .user-card {
            flex: 1;
            max-width: none;
        }

        .glass-nav {
            position: fixed;
            right: 0.9rem;
            bottom: calc(0.9rem + env(safe-area-inset-bottom, 0px));
            left: 0.9rem;
            z-index: 40;
            justify-content: space-around;
            justify-self: stretch;
            padding: 0.4rem 0.5rem;
        }

        .nav-pill {
            justify-content: center;
            width: 46px;
            height: 46px;
            padding: 0;
        }

        .nav-pill__label {
            display: none;
        }
    }

    @media (max-width: 380px) {
        .user-card__role {
            display: none;
        }
    }
</style>

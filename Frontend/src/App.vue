<script setup>
import { computed, onMounted, onUnmounted, ref } from "vue";
import AppNavbar from "./components/AppNavbar.vue";
import DashboardWorkspace from "./components/DashboardWorkspace.vue";
import LoginView from "./views/LoginView.vue";
import {
    canAccessSection,
    clearStoredSession,
    getAllowedSections,
    getStoredSession,
    getStoredTheme,
    setStoredTheme
} from "./services/authService";

const session = ref(getStoredSession());
const theme = ref(getStoredTheme());
const accessWarning = ref("");

const activeSection = ref(
    session.value
        ? pickDefaultSection(getAllowedSections(session.value.user.role))
        : "agenda"
);

let targetX = 65;
let targetY = 35;
let currentX = 65;
let currentY = 35;
let animationFrameId = null;

const allowedSections = computed(() => {
    const currentSession = session.value;
    if (!currentSession?.user?.role) {
        return [];
    }
    return getAllowedSections(currentSession.user.role);
});

function pickDefaultSection(sections) {
    if (sections.includes("dashboard")) {
        return "dashboard";
    }
    return sections[0] || "agenda";
}

function handleAuthenticated(newSession) {
    session.value = newSession;
    accessWarning.value = "";
    activeSection.value = pickDefaultSection(getAllowedSections(newSession.user.role));
}

function handleSelectSection(sectionId) {
    accessWarning.value = "";
    const currentSession = session.value;
    if (!currentSession?.user?.role || !canAccessSection(currentSession.user.role, sectionId)) {
        accessWarning.value = "Tu rol actual no tiene permiso para entrar a esa sección.";
        activeSection.value = pickDefaultSection(allowedSections.value);
        return;
    }
    activeSection.value = sectionId;
}

function handleLogout() {
    clearStoredSession();
    session.value = null;
    accessWarning.value = "";
}

function handleToggleTheme() {
    const nextTheme = theme.value === "dark" ? "light" : "dark";
    theme.value = nextTheme;
    setStoredTheme(nextTheme);
}

function handlePointerMove(event) {
    const width = window.innerWidth || 1;
    const height = window.innerHeight || 1;
    targetX = Math.min(100, Math.max(0, (event.clientX / width) * 100));
    targetY = Math.min(100, Math.max(0, (event.clientY / height) * 100));
}

function stepPointerAura() {
    currentX += (targetX - currentX) * 0.08;
    currentY += (targetY - currentY) * 0.08;
    document.documentElement.style.setProperty("--pointer-x", currentX.toFixed(2));
    document.documentElement.style.setProperty("--pointer-y", currentY.toFixed(2));
    animationFrameId = window.requestAnimationFrame(stepPointerAura);
}

onMounted(() => {
    setStoredTheme(theme.value);

    if (!window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
        window.addEventListener("pointermove", handlePointerMove, { passive: true });
        animationFrameId = window.requestAnimationFrame(stepPointerAura);
    }
});

onUnmounted(() => {
    window.removeEventListener("pointermove", handlePointerMove);
    if (animationFrameId !== null) {
        window.cancelAnimationFrame(animationFrameId);
    }
});
</script>

<template>
    <LoginView v-if="!session"
               :theme="theme"
               @authenticated="handleAuthenticated"
               @toggle-theme="handleToggleTheme" />

    <div v-else class="app-shell">
        <AppNavbar :user="session.user"
                   :allowed-sections="allowedSections"
                   :active-section="activeSection"
                   :theme="theme"
                   @select-section="handleSelectSection"
                   @toggle-theme="handleToggleTheme"
                   @logout="handleLogout" />

        <main class="app-main">
            <p v-if="accessWarning" class="warning-pill" role="alert">
                {{ accessWarning }}
            </p>

            <DashboardWorkspace :user="session.user"
                                :active-section="activeSection"
                                :allowed-sections="allowedSections"
                                @select-section="handleSelectSection" />
        </main>
    </div>
</template>

<style scoped>
    .app-shell {
        width: 100%;
        max-width: 1440px;
        min-height: 100dvh;
        margin: 0 auto;
        padding: 1.35rem 1.25rem 2.25rem;
    }

    .app-main {
        display: flex;
        flex-direction: column;
        gap: 1rem;
    }

    .warning-pill {
        margin: 0;
        padding: 0.75rem 1.1rem;
        border-radius: var(--radius-control);
        background-color: var(--danger-bg);
        color: var(--danger-text);
        font-weight: 500;
    }

    @media (min-width: 1200px) {
        .app-shell {
            padding: 1.75rem 2.5rem 3rem;
        }
    }

    @media (max-width: 768px) {
        .app-shell {
            padding: 1rem 1rem 6.5rem;
        }
    }
</style>

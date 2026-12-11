<script setup>
import { computed, onMounted, onUnmounted, ref } from "vue";
import AgendaWorkspace from "./components/agenda/AgendaWorkspace.vue";
import AppNavbar from "./components/AppNavbar.vue";
import CatalogWorkspace from "./components/CatalogWorkspace.vue";
import DashboardWorkspace from "./components/DashboardWorkspace.vue";
import InventoryWorkspace from "./components/InventoryWorkspace.vue";
import ManagementWorkspace from "./components/ManagementWorkspace.vue";
import MyScheduleWorkspace from "./components/MyScheduleWorkspace.vue";
import PosWorkspace from "./components/pos/PosWorkspace.vue";
import LoginView from "./views/LoginView.vue";
import TabLoader from "./components/ui/TabLoader.vue";
import { setUnauthorizedHandler } from "./services/apiClient";
import {
    canAccessSection,
    clearStoredSession,
    getAllowedSections,
    getStoredSession,
    getStoredTheme,
    hasSessionExpiredByIdleTime,
    setStoredTheme,
    touchSession
} from "./services/authService";

const session = ref(getStoredSession());
const theme = ref(getStoredTheme());
const isBooting = ref(Boolean(session.value));
const accessWarning = ref("");
const loginNotice = ref("");

const activeSection = ref(
    session.value
        ? pickDefaultSection(getAllowedSections(session.value.user.role))
        : "agenda"
);
const chargePreset = ref(null);

let targetX = 65;
let targetY = 35;
let currentX = 65;
let currentY = 35;
let animationFrameId = null;
let idleTimerId = null;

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
    loginNotice.value = "";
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
    if (sectionId !== "pos") {
        chargePreset.value = null;
    }
    activeSection.value = sectionId;
}

function handleChargeAppointment(appointment) {
    chargePreset.value = appointment;
    activeSection.value = "pos";
}

function handleLogout() {
    clearStoredSession();
    session.value = null;
    accessWarning.value = "";
}

function handleUserActivity() {
    if (session.value) {
        touchSession();
    }
}

function checkIdleSession() {
    if (!session.value || !hasSessionExpiredByIdleTime()) {
        return;
    }

    handleLogout();
    loginNotice.value = "Cerramos tu sesión por inactividad. Volvé a iniciar sesión.";
}

function handleVisibilityChange() {
    if (document.visibilityState === "visible") {
        checkIdleSession();
    }
}

function handleUnauthorized() {
    handleLogout();
    loginNotice.value = "Tu sesión expiró. Volvé a iniciar sesión.";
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
    currentX += (targetX - currentX) * 0.05;
    currentY += (targetY - currentY) * 0.05;
    document.documentElement.style.setProperty("--pointer-x", currentX.toFixed(2));
    document.documentElement.style.setProperty("--pointer-y", currentY.toFixed(2));
    animationFrameId = window.requestAnimationFrame(stepPointerAura);
}

onMounted(() => {
    setUnauthorizedHandler(handleUnauthorized);
    setStoredTheme(theme.value);

    if (isBooting.value) {
        window.setTimeout(() => {
            isBooting.value = false;
        }, 700);
    }

    if (!window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
        window.addEventListener("pointermove", handlePointerMove, { passive: true });
        animationFrameId = window.requestAnimationFrame(stepPointerAura);
    }

    window.addEventListener("pointerdown", handleUserActivity, { passive: true });
    window.addEventListener("keydown", handleUserActivity);
    window.addEventListener("touchstart", handleUserActivity, { passive: true });
    document.addEventListener("visibilitychange", handleVisibilityChange);
    idleTimerId = window.setInterval(checkIdleSession, 60000);
});

onUnmounted(() => {
    window.removeEventListener("pointermove", handlePointerMove);
    window.removeEventListener("pointerdown", handleUserActivity);
    window.removeEventListener("keydown", handleUserActivity);
    window.removeEventListener("touchstart", handleUserActivity);
    document.removeEventListener("visibilitychange", handleVisibilityChange);
    if (animationFrameId !== null) {
        window.cancelAnimationFrame(animationFrameId);
    }
    if (idleTimerId !== null) {
        window.clearInterval(idleTimerId);
    }
});
</script>

<template>
    <div v-if="isBooting" class="boot-screen">
        <TabLoader label="Preparando tu espacio..." />
    </div>

    <LoginView v-else-if="!session"
               :theme="theme"
               :notice="loginNotice"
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

            <Transition name="tab-switch" mode="out-in">
                <AgendaWorkspace v-if="activeSection === 'agenda'"
                                 key="agenda"
                                 :user="session.user"
                                 @charge-appointment="handleChargeAppointment" />
                <PosWorkspace v-else-if="activeSection === 'pos'"
                              :key="`pos-${chargePreset?.id ?? 'direct'}`"
                              :user="session.user"
                              :preset="chargePreset"
                              @preset-used="chargePreset = null" />
                <CatalogWorkspace v-else-if="activeSection === 'catalogos'"
                                  key="catalogos"
                                  :user="session.user" />
                <InventoryWorkspace v-else-if="activeSection === 'inventario'"
                                    key="inventario"
                                    :user="session.user" />
                <ManagementWorkspace v-else-if="activeSection === 'gestion'"
                                     key="gestion"
                                     :user="session.user" />
                <MyScheduleWorkspace v-else-if="activeSection === 'horarios'"
                                     key="horarios"
                                     :user="session.user" />
                <DashboardWorkspace v-else
                                    :key="activeSection"
                                    :user="session.user"
                                    :active-section="activeSection"
                                    :allowed-sections="allowedSections"
                                    @select-section="handleSelectSection" />
            </Transition>
        </main>
    </div>
</template>

<style scoped>
    .boot-screen {
        display: flex;
        align-items: center;
        justify-content: center;
        min-height: 100dvh;
        padding: 1.5rem;
    }

    .boot-screen :deep(.tab-loader) {
        width: min(520px, 100%);
    }

    .app-shell {
        width: 100%;
        max-width: 1440px;
        min-height: 100dvh;
        margin: 0 auto;
        padding: 1.1rem 1.25rem 1.25rem;
    }

    .app-main {
        display: flex;
        flex-direction: column;
        gap: 1rem;
    }

    .tab-switch-enter-active,
    .tab-switch-leave-active {
        transition: opacity 0.24s ease, transform 0.3s cubic-bezier(0.22, 0.61, 0.36, 1), filter 0.24s ease;
    }

    .tab-switch-enter-from {
        opacity: 0;
        transform: translateY(10px) scale(0.995);
        filter: blur(5px);
    }

    .tab-switch-leave-to {
        opacity: 0;
        transform: translateY(-6px) scale(0.995);
        filter: blur(3px);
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
            padding: 1.15rem 2rem 0.9rem;
        }
    }

    @media (max-width: 768px) {
        .app-shell {
            padding: 1rem 1rem 6.5rem;
        }
    }

    @media (prefers-reduced-motion: reduce) {
        .tab-switch-enter-active,
        .tab-switch-leave-active {
            transition: none;
        }

        .tab-switch-enter-from,
        .tab-switch-leave-to {
            transform: none;
            filter: none;
        }
    }
</style>

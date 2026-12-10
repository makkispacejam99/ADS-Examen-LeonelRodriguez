<script setup>
import { computed, ref } from "vue";
import { canManageTeam, canManageUsers } from "../services/authService";
import CancelledAppointmentsPanel from "./gestion/CancelledAppointmentsPanel.vue";
import ReportsPanel from "./gestion/ReportsPanel.vue";
import SchedulesPanel from "./catalog/SchedulesPanel.vue";
import StylistsPanel from "./catalog/StylistsPanel.vue";
import UsersPanel from "./gestion/UsersPanel.vue";

const props = defineProps({
    user: {
        type: Object,
        required: true
    }
});

const TABS = [
    { id: "reportes", label: "Reportes" },
    { id: "cancelaciones", label: "Cancelaciones" },
    { id: "estilistas", label: "Estilistas" },
    { id: "horarios", label: "Horarios" },
    { id: "usuarios", label: "Usuarios", adminOnly: true }
];

const canTeam = computed(() => canManageTeam(props.user.role));
const canUsers = computed(() => canManageUsers(props.user.role));

const visibleTabs = computed(() => TABS.filter((tab) => !tab.adminOnly || canUsers.value));
const activeTab = ref(visibleTabs.value.find((tab) => tab.id === "reportes")?.id || visibleTabs.value[0]?.id || "estilistas");
</script>

<template>
    <section class="catalog-workspace" aria-label="Gestión administrativa">
        <header class="catalog-workspace__head">
            <div class="catalog-workspace__heading">
                <span class="catalog-workspace__kicker">Administración</span>
                <h1>Gestión</h1>
                <p class="catalog-workspace__subtitle">Reportes, horarios, estilistas y cuentas del salón.</p>
            </div>

            <nav class="catalog-workspace__tabs" aria-label="Herramientas de gestión">
                <button v-for="tab in visibleTabs"
                        :key="tab.id"
                        type="button"
                        class="catalog-tab"
                        :class="{ 'catalog-tab--active': activeTab === tab.id }"
                        :aria-current="activeTab === tab.id ? 'page' : undefined"
                        @click="activeTab = tab.id">
                    {{ tab.label }}
                </button>
            </nav>
        </header>

        <ReportsPanel v-if="activeTab === 'reportes'" />
        <CancelledAppointmentsPanel v-else-if="activeTab === 'cancelaciones'" />
        <StylistsPanel v-else-if="activeTab === 'estilistas'" :can-manage="canTeam" />
        <SchedulesPanel v-else-if="activeTab === 'horarios'" :can-manage="canTeam" />
        <UsersPanel v-else-if="activeTab === 'usuarios'" :current-user-id="props.user.id" />
    </section>
</template>

<style scoped>
    .catalog-workspace__heading {
        min-width: 0;
    }

    .catalog-workspace__kicker {
        display: inline-flex;
        margin-bottom: 0.3rem;
        padding: 0.18rem 0.6rem;
        border-radius: var(--radius-pill);
        background-color: var(--tone-sand);
        color: var(--tone-ink);
        font-size: 0.74rem;
        font-weight: 700;
    }

    .catalog-workspace__heading h1 {
        font-size: clamp(1.5rem, 2.2vw, 1.9rem);
        line-height: 1.1;
    }

    .catalog-workspace__subtitle {
        margin-top: 0.2rem;
        color: var(--text-secondary);
        font-size: 0.85rem;
    }
</style>

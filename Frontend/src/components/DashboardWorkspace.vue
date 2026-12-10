<script setup>
import { computed, onMounted, ref } from "vue";
import { SECTION_META } from "../data/dashboard";
import { canSeeRevenue, canSeeStock } from "../services/authService";
import { loadDashboardData } from "../services/dashboardService";
import AgendaSearch from "./dashboard/AgendaSearch.vue";
import DashboardActivity from "./dashboard/DashboardActivity.vue";
import DashboardMetrics from "./dashboard/DashboardMetrics.vue";
import DashboardOverview from "./dashboard/DashboardOverview.vue";
import DashboardShortcuts from "./dashboard/DashboardShortcuts.vue";
import StockAlertModal from "./dashboard/StockAlertModal.vue";
import TabLoader from "./ui/TabLoader.vue";

const props = defineProps({
    user: {
        type: Object,
        required: true
    },
    activeSection: {
        type: String,
        required: true
    },
    allowedSections: {
        type: Array,
        required: true
    }
});

const emit = defineEmits(["select-section"]);

const currencyFormatter = new Intl.NumberFormat("es-HN", {
    style: "currency",
    currency: "HNL",
    maximumFractionDigits: 0
});

const MIN_LOADER_MS = 700;
const searchTerm = ref("");
const showStockAlert = ref(false);
const isLoading = ref(true);
const loadError = ref("");
const data = ref(createEmptyData());

const currentMeta = computed(
    () => SECTION_META[props.activeSection] || SECTION_META.dashboard
);

const loadingLabel = computed(() => currentMeta.value.loading || "Preparando tu espacio...");

const filteredAgenda = computed(() => {
    const term = searchTerm.value.trim().toLowerCase();
    if (!term) {
        return data.value.rows;
    }
    return data.value.rows.filter((row) =>
        [row.time, row.title, row.subtitle, row.status].some((value) =>
            (value || "").toLowerCase().includes(term)
        )
    );
});

const metrics = computed(() => {
    const stats = data.value.stats;
    const role = props.user.role;

    if (role === "Estilista") {
        return [
            {
                id: "citas",
                label: "Citas de hoy",
                value: String(stats.appointmentsCount),
                detail: `${stats.completedCount} completadas`,
                icon: "calendar_month",
                tone: "gold"
            },
            {
                id: "proxima",
                label: "Próxima cita",
                value: stats.nextAppointment ? stats.nextAppointment.time : "Sin turnos",
                detail: stats.nextAppointment ? stats.nextAppointment.title : "No hay citas pendientes",
                icon: "schedule",
                tone: "sand"
            },
            {
                id: "listas",
                label: "Completadas",
                value: String(stats.completedCount),
                detail: "del día de hoy",
                icon: "task_alt",
                tone: "clay"
            }
        ];
    }

    const list = [];

    if (role === "Administrador") {
        list.push({
            id: "servicio",
            label: "Servicio más pedido",
            value: stats.topService ? stats.topService.name : "Sin datos",
            detail: stats.topService
                ? `${stats.topService.count} ${stats.topService.count === 1 ? "servicio" : "servicios"}`
                : "Sin citas hoy",
            icon: "auto_awesome",
            tone: "gold"
        });
    } else {
        list.push({
            id: "citas",
            label: "Citas de hoy",
            value: String(stats.appointmentsCount),
            detail: `${stats.inProgressCount} en atención`,
            icon: "calendar_month",
            tone: "gold"
        });
    }

    if (canSeeRevenue(role)) {
        list.push({
            id: "ingresos",
            label: "Cobrado hoy",
            value: currencyFormatter.format(stats.revenue),
            detail: `${stats.salesCount} ventas registradas`,
            icon: "payments",
            tone: "sand"
        });
    }

    if (canSeeStock(role)) {
        list.push({
            id: "stock",
            label: "Stock bajo",
            value: `${stats.lowStockCount} insumos`,
            detail: stats.lowStockCount ? "Revisá el inventario" : "Todo en orden",
            icon: "inventory_2",
            tone: "clay",
            action: stats.lowStockCount ? "Ver insumos" : undefined
        });
    }

    return list;
});

function createEmptyData() {
    return {
        rows: [],
        lowStockItems: [],
        stats: {
            appointmentsCount: 0,
            inProgressCount: 0,
            completedCount: 0,
            revenue: 0,
            salesCount: 0,
            lowStockCount: 0,
            nextAppointment: null,
            topService: null
        }
    };
}

async function loadData() {
    isLoading.value = true;
    loadError.value = "";
    const startedAt = Date.now();

    try {
        data.value = await loadDashboardData(props.user);
    } catch (error) {
        data.value = createEmptyData();
        loadError.value = error.message;
    } finally {
        const remaining = MIN_LOADER_MS - (Date.now() - startedAt);
        if (remaining > 0) {
            await new Promise((resolve) => window.setTimeout(resolve, remaining));
        }
        isLoading.value = false;
    }
}

function openModule(sectionId) {
    emit("select-section", sectionId);
}

function handleRestockConfirm() {
    showStockAlert.value = false;
    openModule("catalogos");
}

onMounted(loadData);
</script>

<template>
    <section class="dash-layout" aria-label="Espacio de trabajo">
        <header class="dash-topbar">
            <div class="dash-topbar__heading">
                <span class="dash-kicker">Hoy</span>
                <h1>{{ currentMeta.title }}</h1>
                <p class="dash-subtitle">{{ currentMeta.subtitle }}</p>
            </div>

            <AgendaSearch v-model="searchTerm" />
        </header>

        <TabLoader v-if="isLoading" :label="loadingLabel" />

        <div v-else-if="loadError" class="dash-state dash-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--primary" @click="loadData">
                Reintentar
            </button>
        </div>

        <template v-else>
            <div class="dash-top-grid">
                <DashboardOverview :user="props.user"
                                   :meta="currentMeta"
                                   :stats="data.stats" />
                <DashboardMetrics :metrics="metrics" @open-stock="showStockAlert = true" />
            </div>

            <div class="dash-bottom-grid">
                <DashboardActivity :rows="filteredAgenda" />

                <DashboardShortcuts :allowed-sections="props.allowedSections"
                                    @select-section="openModule" />
            </div>
        </template>

        <StockAlertModal v-if="showStockAlert"
                         :items="data.lowStockItems"
                         @close="showStockAlert = false"
                         @confirm="handleRestockConfirm" />
    </section>
</template>

<style scoped>
    .dash-layout {
        display: flex;
        flex-direction: column;
        gap: 0.9rem;
        width: 100%;
    }

    .dash-topbar {
        display: flex;
        align-items: flex-end;
        justify-content: space-between;
        gap: 1rem;
        flex-wrap: wrap;
    }

    .dash-topbar__heading {
        min-width: 0;
    }

    .dash-kicker {
        display: inline-flex;
        margin-bottom: 0.3rem;
        padding: 0.18rem 0.6rem;
        border-radius: var(--radius-pill);
        background-color: var(--tone-sand);
        color: var(--tone-ink);
        font-size: 0.74rem;
        font-weight: 700;
    }

    .dash-topbar h1 {
        font-size: clamp(1.5rem, 2.2vw, 1.9rem);
        line-height: 1.1;
    }

    .dash-subtitle {
        margin-top: 0.2rem;
        color: var(--text-secondary);
        font-size: 0.85rem;
    }

    .dash-state {
        padding: 2.5rem 1.25rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-card);
        background-color: var(--surface-card);
        color: var(--text-secondary);
        font-size: 0.92rem;
        text-align: center;
    }

    .dash-state--error {
        display: flex;
        flex-direction: column;
        align-items: center;
        gap: 0.9rem;
        border-color: color-mix(in srgb, var(--danger-text) 25%, transparent);
        background-color: var(--danger-bg);
        color: var(--danger-text);
    }

    .dash-top-grid {
        display: grid;
        grid-template-columns: minmax(280px, 1.3fr) minmax(0, 2fr);
        gap: 0.8rem;
        align-items: stretch;
    }

    .dash-bottom-grid {
        display: grid;
        grid-template-columns: minmax(0, 1.7fr) minmax(250px, 0.9fr);
        gap: 0.8rem;
    }

    @media (max-width: 980px) {
        .dash-top-grid,
        .dash-bottom-grid {
            grid-template-columns: 1fr;
        }
    }

    @media (max-width: 640px) {
        .dash-topbar {
            align-items: flex-start;
        }

        .dash-layout {
            gap: 1rem;
        }
    }
</style>

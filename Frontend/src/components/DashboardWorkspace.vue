<script setup>
import { computed, ref } from "vue";
import { AGENDA_PREVIEW, LOW_STOCK_ITEMS, QUICK_METRICS, SECTION_META } from "../data/dashboard";
import DashboardActivity from "./dashboard/DashboardActivity.vue";
import DashboardMetrics from "./dashboard/DashboardMetrics.vue";
import DashboardOverview from "./dashboard/DashboardOverview.vue";
import DashboardShortcuts from "./dashboard/DashboardShortcuts.vue";
import StockAlertModal from "./dashboard/StockAlertModal.vue";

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

const searchTerm = ref("");
const showStockAlert = ref(false);

const currentMeta = computed(
    () => SECTION_META[props.activeSection] || SECTION_META.dashboard
);

const filteredAgenda = computed(() => {
    const term = searchTerm.value.trim().toLowerCase();
    if (!term) {
        return AGENDA_PREVIEW;
    }
    return AGENDA_PREVIEW.filter((row) =>
        [row.time, row.title, row.stylist, row.status].some((value) =>
            value.toLowerCase().includes(term)
        )
    );
});

function openModule(sectionId) {
    emit("select-section", sectionId);
}

function handleRestockConfirm() {
    showStockAlert.value = false;
    openModule("catalogos");
}
</script>

<template>
    <section class="dash-layout" aria-label="Espacio de trabajo">
        <header class="dash-topbar">
            <div class="dash-topbar__heading">
                <span class="dash-kicker">Hoy</span>
                <h1>{{ currentMeta.title }}</h1>
                <p class="dash-subtitle">{{ currentMeta.subtitle }}</p>
            </div>

            <label class="search-box">
                <span class="material-symbols-rounded" aria-hidden="true">search</span>
                <input v-model="searchTerm"
                       type="text"
                       class="search-box__input"
                       placeholder="Buscar turno o servicio..."
                       aria-label="Buscar turno o servicio" />
                <button v-if="searchTerm"
                        type="button"
                        class="search-box__clear"
                        aria-label="Limpiar búsqueda"
                        title="Limpiar"
                        @click="searchTerm = ''">
                    <span class="material-symbols-rounded" aria-hidden="true">close</span>
                </button>
            </label>
        </header>

        <div class="dash-top-grid">
            <DashboardOverview :user="props.user" :meta="currentMeta" />
            <DashboardMetrics :metrics="QUICK_METRICS" @open-stock="showStockAlert = true" />
        </div>

        <div class="dash-bottom-grid">
            <DashboardActivity :rows="filteredAgenda" />

            <DashboardShortcuts :allowed-sections="props.allowedSections"
                                @select-section="openModule" />
        </div>

        <StockAlertModal v-if="showStockAlert"
                         :items="LOW_STOCK_ITEMS"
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

    .search-box {
        display: inline-flex;
        align-items: center;
        gap: 0.45rem;
        width: clamp(200px, 23vw, 290px);
        max-width: 100%;
        padding: 0.42rem 0.6rem 0.42rem 0.9rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-pill);
        background-color: var(--glass-bg);
        box-shadow: var(--card-shadow);
        color: var(--text-secondary);
        backdrop-filter: blur(14px) saturate(140%);
        -webkit-backdrop-filter: blur(14px) saturate(140%);
    }

    .search-box__input {
        flex: 1;
        min-width: 0;
        border: none;
        background: transparent;
        color: var(--text-primary);
        font-family: var(--font-sans);
        font-size: 0.86rem;
        outline: none;
    }

    .search-box__input::placeholder {
        color: var(--text-secondary);
    }

    .search-box__clear {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 26px;
        height: 26px;
        flex-shrink: 0;
        padding: 0;
        border: none;
        border-radius: var(--radius-pill);
        background-color: var(--bg-elevated);
        color: var(--text-primary);
        cursor: pointer;
        transition: background-color 0.16s ease, color 0.16s ease;
    }

    .search-box__clear:hover {
        background-color: var(--accent-primary);
        color: var(--on-accent);
    }

    .search-box__clear .material-symbols-rounded {
        font-size: 16px;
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

        .search-box {
            width: 100%;
        }

        .dash-layout {
            gap: 1rem;
        }
    }
</style>

<script setup>
import { computed, ref } from "vue";
import { RECENT_ACTIVITY, QUICK_METRICS, SECTION_META } from "../data/dashboard";
import DashboardActivity from "./dashboard/DashboardActivity.vue";
import DashboardMetrics from "./dashboard/DashboardMetrics.vue";
import DashboardOverview from "./dashboard/DashboardOverview.vue";
import DashboardShortcuts from "./dashboard/DashboardShortcuts.vue";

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
const selectedRange = ref("Hoy");

const currentMeta = computed(
    () => SECTION_META[props.activeSection] || SECTION_META.dashboard
);

const filteredActivity = computed(() => {
    const term = searchTerm.value.trim().toLowerCase();
    if (!term) {
        return RECENT_ACTIVITY;
    }
    return RECENT_ACTIVITY.filter((row) =>
        [row.title, row.area, row.status].some((value) => value.toLowerCase().includes(term))
    );
});

function openModule(sectionId) {
    emit("select-section", sectionId);
}
</script>

<template>
    <section class="dash-layout" aria-label="Espacio de trabajo">
        <header class="dash-topbar">
            <div class="dash-topbar__heading">
                <span class="dash-kicker font-italic-accent">{{ selectedRange }}</span>
                <h1>{{ currentMeta.title }}</h1>
                <p class="dash-subtitle">{{ currentMeta.subtitle }}</p>
            </div>

            <label class="search-box">
                <span class="material-symbols-rounded" aria-hidden="true">search</span>
                <input v-model="searchTerm"
                       type="text"
                       class="search-box__input"
                       placeholder="Buscar servicio o área..."
                       aria-label="Buscar servicio o área" />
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
            <DashboardOverview :user="props.user"
                               :meta="currentMeta"
                               v-model:range="selectedRange" />

            <DashboardMetrics :metrics="QUICK_METRICS" />
        </div>

        <div class="dash-bottom-grid">
            <DashboardActivity :rows="filteredActivity"
                               :allowed-sections="props.allowedSections"
                               @select-section="openModule" />

            <DashboardShortcuts :allowed-sections="props.allowedSections"
                                @select-section="openModule" />
        </div>
    </section>
</template>

<style scoped>
    .dash-layout {
        display: flex;
        flex-direction: column;
        gap: 1.4rem;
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
        margin-bottom: 0.35rem;
        padding: 0.2rem 0.65rem;
        border-radius: var(--radius-pill);
        background-color: var(--tone-sage-bg);
        color: var(--tone-sage-text);
        font-size: 0.8rem;
        font-weight: 600;
    }

    .dash-topbar h1 {
        font-size: clamp(1.75rem, 2.6vw, 2.4rem);
        line-height: 1.12;
    }

    .dash-subtitle {
        margin-top: 0.35rem;
        color: var(--text-secondary);
        font-size: 0.92rem;
    }

    .search-box {
        display: inline-flex;
        align-items: center;
        gap: 0.45rem;
        width: clamp(220px, 26vw, 320px);
        max-width: 100%;
        padding: 0.45rem 0.65rem 0.45rem 0.95rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-pill);
        background-color: var(--glass-bg);
        box-shadow: var(--card-shadow);
        color: var(--text-secondary);
        backdrop-filter: blur(16px) saturate(150%);
        -webkit-backdrop-filter: blur(16px) saturate(150%);
    }

    .search-box__input {
        flex: 1;
        min-width: 0;
        border: none;
        background: transparent;
        color: var(--text-primary);
        font-family: var(--font-sans);
        font-size: 0.88rem;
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
        grid-template-columns: minmax(300px, 1fr) minmax(0, 1.55fr);
        gap: 1.25rem;
        align-items: stretch;
    }

    .dash-bottom-grid {
        display: grid;
        grid-template-columns: minmax(0, 1.55fr) minmax(270px, 0.9fr);
        gap: 1.25rem;
    }

    @media (max-width: 1120px) {
        .dash-top-grid {
            grid-template-columns: 1fr;
        }
    }

    @media (max-width: 1040px) {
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
            gap: 1.1rem;
        }
    }
</style>

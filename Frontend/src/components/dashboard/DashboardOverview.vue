<script setup>
import { WEEK_ACTIVITY } from "../../data/dashboard";

const props = defineProps({
    user: {
        type: Object,
        required: true
    },
    meta: {
        type: Object,
        required: true
    }
});

const range = defineModel("range", {
    type: String,
    required: true
});

const RANGE_OPTIONS = ["Hoy", "Semana"];
</script>

<template>
    <article class="surface-card overview-card">
        <div class="overview-card__head">
            <div>
                <span class="card-tag">Ritmo operativo</span>
                <h2>Hola, <span class="font-italic-accent">{{ props.user.name }}</span></h2>
            </div>

            <div class="range-pills" role="group" aria-label="Rango de tiempo">
                <button v-for="option in RANGE_OPTIONS"
                        :key="option"
                        type="button"
                        class="range-btn"
                        :class="{ 'range-btn--active': range === option }"
                        :aria-pressed="range === option"
                        @click="range = option">
                    {{ option }}
                </button>
            </div>
        </div>

        <p class="overview-copy">
            Módulo activo: <strong>{{ props.meta.title }}</strong>. Estructura lista para conectar
            los datos en vivo del backend del salón.
        </p>

        <div class="overview-chart" role="img" aria-label="Actividad de los últimos siete días">
            <div class="chart-head">
                <span class="chart-caption">Ritmo semanal</span>
                <span class="chart-note">+18% vs. semana anterior</span>
            </div>

            <div class="chart-bars" aria-hidden="true">
                <span v-for="(value, index) in WEEK_ACTIVITY.values"
                      :key="`bar-${index}`"
                      class="chart-bar"
                      :class="{ 'chart-bar--active': index === WEEK_ACTIVITY.todayIndex }"
                      :style="{ height: `${value}%` }"></span>
            </div>

            <div class="chart-labels" aria-hidden="true">
                <span v-for="(label, index) in WEEK_ACTIVITY.labels"
                      :key="`label-${index}`"
                      :class="{ 'chart-label--active': index === WEEK_ACTIVITY.todayIndex }">
                    {{ label }}
                </span>
            </div>
        </div>
    </article>
</template>

<style scoped>
    .overview-card {
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        gap: 1.1rem;
    }

    .overview-card__head {
        display: flex;
        align-items: flex-start;
        justify-content: space-between;
        gap: 0.75rem;
        flex-wrap: wrap;
    }

    .card-tag {
        display: inline-flex;
        padding: 0.22rem 0.65rem;
        border-radius: var(--radius-pill);
        background-color: var(--tone-caramel-bg);
        color: var(--tone-caramel-text);
        font-size: 0.72rem;
        font-weight: 700;
        letter-spacing: 0.06em;
        text-transform: uppercase;
    }

    .overview-card h2 {
        margin-top: 0.3rem;
        font-size: clamp(1.35rem, 2vw, 1.6rem);
        line-height: 1.2;
    }

    .range-pills {
        display: inline-flex;
        gap: 0.25rem;
        padding: 0.25rem;
        border-radius: var(--radius-pill);
        background-color: color-mix(in srgb, var(--bg-elevated) 70%, transparent);
    }

    .range-btn {
        padding: 0.35rem 0.75rem;
        border: none;
        border-radius: var(--radius-pill);
        background: transparent;
        color: var(--text-secondary);
        font-family: var(--font-sans);
        font-size: 0.8rem;
        font-weight: 600;
        cursor: pointer;
        transition: background-color 0.16s ease, color 0.16s ease;
    }

    .range-btn:hover {
        color: var(--text-primary);
    }

    .range-btn--active,
    .range-btn--active:hover {
        background-color: var(--accent-primary);
        color: var(--on-accent);
    }

    .overview-copy {
        color: var(--text-secondary);
        font-size: 0.92rem;
        line-height: 1.55;
    }

    .overview-copy strong {
        color: var(--text-primary);
    }

    .overview-chart {
        display: flex;
        flex-direction: column;
        gap: 0.5rem;
        padding-top: 0.95rem;
        border-top: 1px solid var(--border-subtle);
    }

    .chart-head {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 0.5rem;
    }

    .chart-caption {
        color: var(--text-secondary);
        font-size: 0.75rem;
        font-weight: 700;
        letter-spacing: 0.05em;
        text-transform: uppercase;
    }

    .chart-note {
        padding: 0.18rem 0.55rem;
        border-radius: var(--radius-pill);
        background-color: var(--status-ready-bg);
        color: var(--status-ready-text);
        font-size: 0.74rem;
        font-weight: 700;
        white-space: nowrap;
    }

    .chart-bars {
        display: flex;
        align-items: flex-end;
        gap: 0.4rem;
        height: 78px;
    }

    .chart-bar {
        flex: 1;
        min-height: 8px;
        border-radius: 8px 8px 4px 4px;
        background-color: var(--chart-bar);
        transition: background-color 0.16s ease;
    }

    .chart-bar--active {
        background-color: var(--chart-bar-active);
        box-shadow: 0 10px 20px color-mix(in srgb, var(--palette-caramel) 36%, transparent);
    }

    .chart-labels {
        display: flex;
        gap: 0.4rem;
    }

    .chart-labels span {
        flex: 1;
        color: var(--chart-label);
        font-size: 0.7rem;
        font-weight: 600;
        text-align: center;
    }

    .chart-label--active {
        color: var(--accent-secondary);
        font-weight: 700;
    }
</style>

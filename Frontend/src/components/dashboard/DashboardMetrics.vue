<script setup>
const props = defineProps({
    metrics: {
        type: Array,
        required: true
    }
});
</script>

<template>
    <div class="metrics-grid">
        <article v-for="metric in props.metrics"
                 :key="metric.id"
                 :class="['surface-card', 'metric-card', `metric-card--${metric.variant}`]">
            <div class="metric-card__top">
                <span class="metric-label">{{ metric.label }}</span>
                <span :class="['metric-chip', `metric-chip--${metric.tone}`]" aria-hidden="true">
                    <span class="material-symbols-rounded">{{ metric.icon }}</span>
                </span>
            </div>

            <strong class="metric-value">{{ metric.value }}</strong>

            <div class="metric-footer">
                <span class="metric-detail">{{ metric.detail }}</span>
                <span v-if="metric.trend" class="metric-trend">{{ metric.trend }}</span>
            </div>

            <div v-if="metric.progress"
                 class="metric-progress"
                 role="img"
                 :aria-label="`${metric.progress}% de stock disponible`">
                <span :style="{ width: `${metric.progress}%` }"></span>
            </div>
        </article>
    </div>
</template>

<style scoped>
    .metrics-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(170px, 1fr));
        gap: 1rem;
    }

    .metric-card {
        display: flex;
        flex-direction: column;
        gap: 0.6rem;
        min-width: 0;
        padding: 1.3rem 1.35rem;
    }

    .metric-card--accent {
        border-color: transparent;
        background: var(--kpi-accent-bg);
        box-shadow: 0 20px 38px color-mix(in srgb, var(--palette-mocha) 34%, transparent);
    }

    .metric-card__top {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 0.6rem;
    }

    .metric-label {
        color: var(--text-primary);
        font-size: 0.86rem;
        font-weight: 600;
        line-height: 1.25;
    }

    .metric-chip {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 34px;
        height: 34px;
        flex-shrink: 0;
        border-radius: var(--radius-pill);
        background-color: var(--kpi-chip-bg);
        color: var(--accent-secondary);
    }

    .metric-chip--caramel {
        background-color: var(--tone-caramel-bg);
        color: var(--tone-caramel-text);
    }

    .metric-chip--sage {
        background-color: var(--tone-sage-bg);
        color: var(--tone-sage-text);
    }

    .metric-chip--clay {
        background-color: var(--tone-clay-bg);
        color: var(--tone-clay-text);
    }

    .metric-chip .material-symbols-rounded {
        font-size: 18px;
    }

    .metric-value {
        color: var(--metric-value-color);
        font-family: var(--font-display);
        font-style: italic;
        font-size: clamp(1.65rem, 2.3vw, 2rem);
        font-weight: 700;
        line-height: 1.05;
    }

    .metric-footer {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 0.5rem;
        margin-top: auto;
    }

    .metric-detail {
        color: var(--text-secondary);
        font-size: 0.82rem;
        line-height: 1.3;
    }

    .metric-trend {
        padding: 0.2rem 0.55rem;
        border-radius: var(--radius-pill);
        background-color: var(--status-ready-bg);
        color: var(--status-ready-text);
        font-size: 0.74rem;
        font-weight: 700;
        white-space: nowrap;
    }

    .metric-progress {
        height: 6px;
        border-radius: var(--radius-pill);
        background-color: var(--metric-progress-track);
        overflow: hidden;
    }

    .metric-progress span {
        display: block;
        height: 100%;
        border-radius: inherit;
        background-color: var(--metric-progress-fill);
    }

    .metric-card--accent .metric-label,
    .metric-card--accent .metric-value {
        color: var(--kpi-accent-text);
    }

    .metric-card--accent .metric-chip {
        background-color: var(--kpi-chip-bg);
        color: var(--kpi-accent-text);
    }

    .metric-card--accent .metric-detail {
        color: var(--kpi-accent-muted);
    }

    .metric-card--accent .metric-trend {
        background-color: var(--kpi-chip-bg);
        color: var(--kpi-accent-text);
    }

    @media (max-width: 640px) {
        .metrics-grid {
            grid-template-columns: 1fr;
        }
    }
</style>

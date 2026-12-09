<script setup>
const props = defineProps({
    metrics: {
        type: Array,
        required: true
    }
});

const emit = defineEmits(["open-stock"]);
</script>

<template>
    <div class="metrics-grid">
        <article v-for="metric in props.metrics"
                 :key="metric.id"
                 :class="['surface-card', 'metric-card', `metric-card--${metric.tone}`]">
            <div class="metric-card__top">
                <span :class="['metric-icon', `metric-icon--${metric.tone}`]" aria-hidden="true">
                    <span class="material-symbols-rounded">{{ metric.icon }}</span>
                </span>
                <span v-if="metric.trend" class="metric-trend">{{ metric.trend }}</span>
            </div>

            <span class="metric-label">{{ metric.label }}</span>
            <strong :class="['metric-value', { 'metric-value--name': metric.id === 'servicio' }]"
                    :title="metric.id === 'servicio' ? metric.value : undefined">
                {{ metric.value }}
            </strong>

            <span v-if="metric.level"
                  class="metric-level"
                  role="img"
                  :aria-label="`Stock al ${metric.level}% del mínimo`">
                <span class="metric-level__fill" :style="{ width: `${metric.level}%` }"></span>
            </span>

            <div class="metric-footer">
                <span class="metric-detail">{{ metric.detail }}</span>
                <button v-if="metric.action"
                        type="button"
                        class="metric-action"
                        @click="emit('open-stock')">
                    {{ metric.action }}
                </button>
            </div>
        </article>
    </div>
</template>

<style scoped>
    .metrics-grid {
        display: grid;
        grid-template-columns: repeat(3, minmax(0, 1fr));
        gap: 0.9rem;
    }

    .metric-card {
        display: flex;
        flex-direction: column;
        gap: 0.3rem;
        min-width: 0;
        padding: 0.95rem 1.05rem;
        border-color: var(--metric-gold-border);
    }

    .metric-card--gold {
        background-color: var(--metric-gold-bg);
        border-color: var(--metric-gold-border);
    }

    .metric-card--sand {
        background-color: var(--metric-sand-bg);
        border-color: var(--metric-sand-border);
    }

    .metric-card--clay {
        background-color: var(--metric-clay-bg);
        border-color: var(--metric-clay-border);
    }

    .metric-card__top {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 0.5rem;
    }

    .metric-icon {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 32px;
        height: 32px;
        flex-shrink: 0;
        border-radius: 50%;
        color: var(--tone-ink);
    }

    .metric-icon--gold {
        background-color: var(--tone-gold);
    }

    .metric-icon--sand {
        background-color: var(--tone-sand);
    }

    .metric-icon--clay {
        background-color: var(--tone-clay);
    }

    .metric-icon .material-symbols-rounded {
        font-size: 18px;
    }

    .metric-label {
        color: var(--text-secondary);
        font-size: 0.78rem;
        font-weight: 600;
        line-height: 1.25;
    }

    .metric-value {
        color: var(--metric-value-color);
        font-family: var(--font-display);
        font-style: italic;
        font-size: clamp(1.35rem, 1.9vw, 1.6rem);
        font-weight: 700;
        line-height: 1.05;
    }

    .metric-value--name {
        overflow: hidden;
        font-size: clamp(1.05rem, 1.5vw, 1.3rem);
        line-height: 1.15;
        letter-spacing: -0.01em;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    .metric-footer {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 0.5rem;
        margin-top: auto;
        padding-top: 0.15rem;
    }

    .metric-level {
        display: block;
        width: 100%;
        height: 4px;
        overflow: hidden;
        border-radius: var(--radius-pill);
        background-color: var(--metric-progress-track);
    }

    .metric-level__fill {
        display: block;
        height: 100%;
        border-radius: inherit;
        background-color: color-mix(in srgb, var(--text-primary) 58%, transparent);
    }

    .metric-detail {
        color: var(--text-secondary);
        font-size: 0.76rem;
        line-height: 1.3;
    }

    .metric-trend {
        padding: 0.16rem 0.5rem;
        border-radius: var(--radius-pill);
        background-color: var(--status-ready-bg);
        color: var(--status-ready-text);
        font-size: 0.72rem;
        font-weight: 700;
        white-space: nowrap;
    }

    .metric-action {
        padding: 0.32rem 0.8rem;
        border: none;
        border-radius: var(--radius-pill);
        background-color: var(--accent-primary);
        color: var(--on-accent);
        font-family: var(--font-sans);
        font-size: 0.76rem;
        font-weight: 700;
        white-space: nowrap;
        cursor: pointer;
        transition: background-color 0.16s ease;
    }

    .metric-action:hover {
        background-color: var(--accent-hover);
    }

    @media (max-width: 720px) {
        .metrics-grid {
            grid-template-columns: 1fr;
        }
    }
</style>

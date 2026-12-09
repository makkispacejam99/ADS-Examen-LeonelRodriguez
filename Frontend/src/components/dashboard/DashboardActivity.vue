<script setup>
const props = defineProps({
    rows: {
        type: Array,
        required: true
    },
    allowedSections: {
        type: Array,
        required: true
    }
});

const emit = defineEmits(["select-section"]);
</script>

<template>
    <article class="surface-card activity-card">
        <div class="activity-head">
            <h3>Actividad del salón</h3>
            <span class="count-chip">{{ props.rows.length }} registros</span>
        </div>

        <ul v-if="props.rows.length" class="activity-list">
            <li v-for="row in props.rows"
                :key="row.id"
                :class="['activity-row', `activity-row--${row.tone}`]">
                <div class="activity-row__main">
                    <span :class="['activity-icon', `activity-icon--${row.tone}`]" aria-hidden="true">
                        <span class="material-symbols-rounded">{{ row.icon }}</span>
                    </span>

                    <div class="activity-row__info">
                        <strong>{{ row.title }}</strong>
                        <span>{{ row.area }}</span>
                    </div>
                </div>

                <button type="button"
                        :class="['pill-btn', 'activity-row__action', `activity-row__action--${row.tone}`]"
                        :disabled="!props.allowedSections.includes(row.target)"
                        @click="emit('select-section', row.target)">
                    {{ row.status }}
                </button>
            </li>
        </ul>

        <p v-else class="activity-empty">
            No encontramos movimientos que coincidan con tu búsqueda.
        </p>
    </article>
</template>

<style scoped>
    .activity-card {
        min-width: 0;
    }

    .activity-head {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 0.75rem;
        margin-bottom: 0.95rem;
    }

    .activity-head h3 {
        font-size: 1.25rem;
    }

    .count-chip {
        padding: 0.25rem 0.7rem;
        border-radius: var(--radius-pill);
        background-color: color-mix(in srgb, var(--bg-elevated) 75%, transparent);
        color: var(--text-primary);
        font-size: 0.78rem;
        font-weight: 600;
        white-space: nowrap;
    }

    .activity-list {
        display: flex;
        flex-direction: column;
        gap: 0.65rem;
        margin: 0;
        padding: 0;
        list-style: none;
    }

    .activity-row {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 0.75rem;
        padding: 0.8rem 0.95rem;
        border: 1px solid var(--border-subtle);
        border-left-width: 3px;
        border-radius: var(--radius-control);
        background-color: color-mix(in srgb, var(--bg-elevated) 38%, transparent);
    }

    .activity-row--caramel {
        border-left-color: var(--palette-caramel);
    }

    .activity-row--sage {
        border-left-color: var(--palette-sage);
    }

    .activity-row--clay {
        border-left-color: var(--palette-tan);
    }

    .activity-row__main {
        display: flex;
        align-items: center;
        gap: 0.7rem;
        min-width: 0;
    }

    .activity-icon {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 38px;
        height: 38px;
        flex-shrink: 0;
        border-radius: var(--radius-control);
    }

    .activity-icon .material-symbols-rounded {
        font-size: 19px;
    }

    .activity-icon--caramel {
        background-color: var(--tone-caramel-bg);
        color: var(--tone-caramel-text);
    }

    .activity-icon--sage {
        background-color: var(--tone-sage-bg);
        color: var(--tone-sage-text);
    }

    .activity-icon--clay {
        background-color: var(--tone-clay-bg);
        color: var(--tone-clay-text);
    }

    .activity-row__info {
        display: flex;
        flex-direction: column;
        gap: 0.15rem;
        min-width: 0;
    }

    .activity-row__info strong {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    .activity-row__info span {
        color: var(--text-secondary);
        font-size: 0.8rem;
    }

    .activity-row__action {
        flex-shrink: 0;
        padding: 0.45rem 0.95rem;
        font-size: 0.82rem;
        border-color: transparent;
    }

    .activity-row__action--caramel {
        background-color: var(--tone-caramel-bg);
        color: var(--tone-caramel-text);
    }

    .activity-row__action--sage {
        background-color: var(--tone-sage-bg);
        color: var(--tone-sage-text);
    }

    .activity-row__action--clay {
        background-color: var(--tone-clay-bg);
        color: var(--tone-clay-text);
    }

    .activity-row__action:hover {
        border-color: transparent;
        filter: saturate(140%) brightness(1.02);
    }

    .activity-empty {
        padding: 1.5rem 0.5rem;
        color: var(--text-secondary);
        font-size: 0.9rem;
        text-align: center;
    }

    @media (max-width: 640px) {
        .activity-row {
            flex-direction: column;
            align-items: flex-start;
        }

        .activity-row__main {
            width: 100%;
        }

        .activity-row__action {
            width: 100%;
        }
    }
</style>

<script setup>
const props = defineProps({
    rows: {
        type: Array,
        required: true
    }
});

function formatTime(value) {
    const [hour, minute] = value.split(":").map(Number);
    const suffix = hour >= 12 ? "p. m." : "a. m.";
    return `${hour % 12 || 12}:${String(minute).padStart(2, "0")} ${suffix}`;
}
</script>

<template>
    <article class="surface-card agenda-card">
        <header class="agenda-head">
            <div>
                <span class="agenda-kicker">Agenda</span>
                <h3>Turnos de hoy</h3>
            </div>
            <span class="agenda-count">{{ props.rows.length }} turnos</span>
        </header>

        <ul v-if="props.rows.length" class="agenda-list">
            <li v-for="row in props.rows" :key="row.id" class="agenda-row" :class="{ 'agenda-row--cancelada': row.status === 'Cancelada' }">
                <span class="agenda-time">{{ formatTime(row.time) }}</span>

                <div class="agenda-info">
                    <strong>{{ row.title }}</strong>
                    <span>{{ row.subtitle }}</span>
                </div>

                <span :class="['agenda-status', `agenda-status--${row.tone}`]">
                    {{ row.status }}
                </span>
            </li>
        </ul>

        <p v-else class="agenda-empty">
            No hay turnos para hoy.
        </p>
    </article>
</template>

<style scoped>
    .agenda-card {
        min-width: 0;
        padding: 1.1rem;
    }

    .agenda-head {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 0.75rem;
        margin-bottom: 0.6rem;
    }

    .agenda-kicker {
        display: block;
        margin-bottom: 0.1rem;
        color: var(--accent-secondary);
        font-size: 0.72rem;
        font-weight: 700;
        letter-spacing: 0.05em;
        text-transform: uppercase;
    }

    .agenda-head h3 {
        font-size: 1.15rem;
        line-height: 1.2;
    }

    .agenda-count {
        padding: 0.22rem 0.65rem;
        border-radius: var(--radius-pill);
        background-color: color-mix(in srgb, var(--tone-sand) 46%, transparent);
        color: var(--text-primary);
        font-size: 0.74rem;
        font-weight: 600;
        white-space: nowrap;
    }

    .agenda-list {
        display: flex;
        flex-direction: column;
        gap: 0.4rem;
        margin: 0;
        padding: 0;
        list-style: none;
    }

    .agenda-row {
        display: flex;
        align-items: center;
        gap: 0.75rem;
        padding: 0.45rem 0.75rem;
        border: none;
        border-radius: var(--radius-control);
        background-color: color-mix(in srgb, var(--bg-elevated) 42%, transparent);
    }

    .agenda-time {
        width: 96px;
        flex-shrink: 0;
        color: var(--accent-secondary);
        font-family: var(--font-display);
        font-style: italic;
        font-size: 1.05rem;
        font-weight: 700;
        white-space: nowrap;
    }

    .agenda-info {
        display: flex;
        flex-direction: column;
        gap: 0.1rem;
        min-width: 0;
        flex: 1;
    }

    .agenda-info strong,
    .agenda-info span {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    .agenda-info strong {
        font-size: 0.9rem;
    }

    .agenda-info span {
        color: var(--text-secondary);
        font-size: 0.76rem;
    }

    .agenda-status {
        flex-shrink: 0;
        padding: 0.26rem 0.65rem;
        border: none;
        border-radius: var(--radius-pill);
        font-size: 0.74rem;
        font-weight: 700;
        white-space: nowrap;
    }

    .agenda-status--progress {
        background-color: var(--status-progress-bg);
        color: var(--status-progress-text);
    }

    .agenda-status--ready,
    .agenda-status--sand {
        background-color: var(--status-ready-bg);
        color: var(--status-ready-text);
    }

    .agenda-status--done {
        background-color: var(--status-done-bg);
        color: var(--status-done-text);
    }

    .agenda-status--cancel {
        background-color: var(--status-cancel-bg);
        color: var(--status-cancel-text);
    }

    .agenda-status--neutral,
    .agenda-status--clay {
        background-color: var(--status-neutral-bg);
        color: var(--status-neutral-text);
    }

    .agenda-row--cancelada {
        background-color: var(--status-cancel-soft-bg);
    }

    .agenda-empty {
        padding: 1.2rem 0.5rem;
        color: var(--text-secondary);
        font-size: 0.88rem;
        text-align: center;
    }

    @media (max-width: 640px) {
        .agenda-row {
            gap: 0.5rem;
            padding: 0.45rem 0.6rem;
        }

        .agenda-time {
            width: auto;
            font-size: 0.92rem;
        }

        .agenda-info {
            flex: 0 1 auto;
        }

        .agenda-status {
            padding: 0.22rem 0.55rem;
            font-size: 0.7rem;
        }
    }
</style>

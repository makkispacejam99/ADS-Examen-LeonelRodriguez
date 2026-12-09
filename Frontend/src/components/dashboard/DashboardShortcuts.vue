<script setup>
const props = defineProps({
    allowedSections: {
        type: Array,
        required: true
    }
});

const emit = defineEmits(["select-section"]);
</script>

<template>
    <article class="shortcuts-card">
        <span class="shortcuts-badge">Acceso directo</span>
        <h3>Atajos del <span class="font-italic-accent">salón</span></h3>
        <p class="shortcuts-copy">
            Saltá rápido entre tus secciones habilitadas sin perder el estado de tu sesión.
        </p>

        <div class="shortcuts-actions">
            <button v-if="props.allowedSections.includes('agenda')"
                    type="button"
                    class="pill-btn shortcut-btn shortcut-btn--solid"
                    @click="emit('select-section', 'agenda')">
                <span class="material-symbols-rounded" aria-hidden="true">calendar_month</span>
                <span>Ir a Agenda</span>
            </button>

            <button v-if="props.allowedSections.includes('pos')"
                    type="button"
                    class="pill-btn shortcut-btn shortcut-btn--ghost"
                    @click="emit('select-section', 'pos')">
                <span class="material-symbols-rounded" aria-hidden="true">point_of_sale</span>
                <span>Abrir Cobro POS</span>
            </button>
        </div>
    </article>
</template>

<style scoped>
    .shortcuts-card {
        position: relative;
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        gap: 0.9rem;
        overflow: hidden;
        padding: 1.5rem;
        border: 1px solid transparent;
        border-radius: var(--radius-card);
        background: var(--shortcut-bg);
        box-shadow: 0 20px 42px color-mix(in srgb, var(--palette-espresso) 26%, transparent);
        color: var(--shortcut-text);
    }

    .shortcuts-card::before {
        content: "";
        position: absolute;
        top: -58px;
        right: -46px;
        width: 150px;
        height: 150px;
        border-radius: 50%;
        border: 1px solid var(--shortcut-chip);
        pointer-events: none;
    }

    .shortcuts-badge {
        width: fit-content;
        padding: 0.25rem 0.7rem;
        border-radius: var(--radius-pill);
        background-color: var(--shortcut-chip);
        color: var(--shortcut-text);
        font-size: 0.74rem;
        font-weight: 700;
        letter-spacing: 0.05em;
        text-transform: uppercase;
    }

    .shortcuts-card h3 {
        font-size: 1.25rem;
        color: var(--shortcut-text);
    }

    .shortcuts-copy {
        color: var(--shortcut-muted);
        font-size: 0.9rem;
        line-height: 1.5;
    }

    .shortcuts-actions {
        display: flex;
        flex-direction: column;
        gap: 0.55rem;
        margin-top: auto;
    }

    .shortcut-btn {
        border-color: transparent;
        font-weight: 700;
    }

    .shortcut-btn--solid {
        background-color: var(--palette-cream);
        color: var(--palette-espresso);
    }

    .shortcut-btn--solid:hover {
        background-color: var(--palette-white);
        color: var(--palette-espresso);
        border-color: transparent;
    }

    .shortcut-btn--ghost {
        background-color: var(--shortcut-chip);
        color: var(--shortcut-text);
    }

    .shortcut-btn--ghost:hover {
        background-color: color-mix(in srgb, var(--shortcut-chip) 70%, var(--palette-cream));
        color: var(--shortcut-text);
        border-color: transparent;
    }
</style>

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
        <div class="shortcuts-intro">
            <h3>Atajos del salón</h3>
            <p class="shortcuts-copy">
                Entrá directo a tus tareas sin perder la sesión.
            </p>
        </div>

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
        display: flex;
        flex-direction: column;
        gap: 1rem;
        min-width: 0;
        align-self: start;
        padding: 1.1rem;
        border: 1px solid transparent;
        border-radius: var(--radius-card);
        background: var(--shortcut-bg);
        box-shadow: 0 14px 32px color-mix(in srgb, var(--palette-ink) 26%, transparent);
        color: var(--shortcut-text);
    }

    .shortcuts-intro {
        display: flex;
        flex-direction: column;
        gap: 0.45rem;
    }

    .shortcuts-card h3 {
        font-size: 1.15rem;
        color: var(--shortcut-text);
    }

    .shortcuts-copy {
        color: var(--shortcut-muted);
        font-size: 0.84rem;
        line-height: 1.45;
    }

    .shortcuts-actions {
        display: flex;
        gap: 0.5rem;
    }

    .shortcut-btn {
        flex: 1;
        min-width: 0;
        border-color: transparent;
        font-size: 0.84rem;
        font-weight: 700;
    }

    .shortcut-btn--solid {
        background-color: var(--palette-white);
        color: var(--palette-ink);
    }

    .shortcut-btn--solid:hover {
        background-color: var(--palette-cream);
        color: var(--palette-ink);
        border-color: transparent;
    }

    .shortcut-btn--ghost {
        border: 1px solid color-mix(in srgb, var(--palette-cream) 45%, transparent);
        background-color: transparent;
        color: var(--shortcut-text);
    }

    .shortcut-btn--ghost:hover {
        background-color: color-mix(in srgb, var(--palette-cream) 12%, transparent);
        color: var(--shortcut-text);
        border-color: color-mix(in srgb, var(--palette-cream) 72%, transparent);
    }

    @media (max-width: 980px) {
        .shortcuts-card {
            align-self: stretch;
        }
    }

    @media (max-width: 640px) {
        .shortcuts-actions {
            flex-direction: column;
        }
    }
</style>

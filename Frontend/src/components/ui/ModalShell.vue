<script setup>
import { onMounted, onUnmounted } from "vue";

defineProps({
    title: {
        type: String,
        required: true
    },
    subtitle: {
        type: String,
        default: ""
    },
    wide: {
        type: Boolean,
        default: false
    }
});

const emit = defineEmits(["close"]);

function handleKeydown(event) {
    if (event.key === "Escape") {
        emit("close");
    }
}

onMounted(() => {
    window.addEventListener("keydown", handleKeydown);
});

onUnmounted(() => {
    window.removeEventListener("keydown", handleKeydown);
});
</script>

<template>
    <Teleport to="body">
        <div class="modal-backdrop" @mousedown.self="emit('close')">
            <div class="modal-panel"
                 :class="{ 'modal-panel--wide': wide }"
                 role="dialog"
                 aria-modal="true"
                 :aria-label="title">
                <header class="modal-panel__head">
                    <div class="modal-panel__heading">
                        <h2>{{ title }}</h2>
                        <p v-if="subtitle" class="modal-panel__subtitle">{{ subtitle }}</p>
                    </div>

                    <button type="button"
                            class="modal-close"
                            aria-label="Cerrar"
                            title="Cerrar"
                            @click="emit('close')">
                        <span class="material-symbols-rounded" aria-hidden="true">close</span>
                    </button>
                </header>

                <div class="modal-panel__body">
                    <slot />
                </div>

                <footer v-if="$slots.footer" class="modal-panel__foot">
                    <slot name="footer" />
                </footer>
            </div>
        </div>
    </Teleport>
</template>

<style scoped>
    .modal-backdrop {
        position: fixed;
        inset: 0;
        z-index: 60;
        display: flex;
        align-items: center;
        justify-content: center;
        padding: 1rem;
        background-color: color-mix(in srgb, var(--palette-ink) 42%, transparent);
        backdrop-filter: blur(4px);
        -webkit-backdrop-filter: blur(4px);
        animation: modal-fade 0.2s ease both;
    }

    .modal-panel {
        display: flex;
        flex-direction: column;
        width: min(440px, 100%);
        max-height: min(86vh, 720px);
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-card);
        background-color: var(--bg-surface);
        box-shadow: 0 24px 60px color-mix(in srgb, var(--palette-ink) 30%, transparent);
        animation: modal-rise 0.24s cubic-bezier(0.22, 0.61, 0.36, 1) both;
    }

    .modal-panel--wide {
        width: min(620px, 100%);
    }

    .modal-panel__head {
        display: flex;
        align-items: flex-start;
        justify-content: space-between;
        gap: 0.75rem;
        padding: 1.1rem 1.2rem 0.7rem;
    }

    .modal-panel__heading {
        min-width: 0;
    }

    .modal-panel__head h2 {
        font-size: 1.2rem;
        line-height: 1.2;
    }

    .modal-panel__subtitle {
        margin-top: 0.2rem;
        font-size: 0.8rem;
        color: var(--text-secondary);
    }

    .modal-close {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 32px;
        height: 32px;
        flex-shrink: 0;
        padding: 0;
        border: 1px solid var(--border-subtle);
        border-radius: var(--radius-pill);
        background-color: transparent;
        color: var(--text-primary);
        cursor: pointer;
        transition: background-color 0.16s ease;
    }

    .modal-close:hover {
        background-color: var(--bg-elevated);
    }

    .modal-panel__body {
        padding: 0.2rem 1.2rem 1.1rem;
        overflow-y: auto;
    }

    .modal-panel__foot {
        display: flex;
        justify-content: flex-end;
        gap: 0.5rem;
        padding: 0.85rem 1.2rem 1.1rem;
        border-top: 1px solid var(--border-subtle);
    }

    @keyframes modal-fade {
        from {
            opacity: 0;
        }

        to {
            opacity: 1;
        }
    }

    @keyframes modal-rise {
        from {
            opacity: 0;
            transform: translateY(12px) scale(0.98);
        }

        to {
            opacity: 1;
            transform: none;
        }
    }

    @media print {
        .modal-backdrop:has(.receipt) {
            position: static !important;
            inset: auto !important;
            display: block !important;
            width: auto !important;
            height: auto !important;
            padding: 0 !important;
            background: transparent !important;
            backdrop-filter: none !important;
            -webkit-backdrop-filter: none !important;
        }

        .modal-panel:has(.receipt) {
            width: 100% !important;
            max-height: none !important;
            height: auto !important;
            border: none !important;
            box-shadow: none !important;
        }

        .modal-panel:has(.receipt) .modal-panel__body {
            overflow: visible !important;
        }
    }

    @media (prefers-reduced-motion: reduce) {
        .modal-backdrop,
        .modal-panel {
            animation: none;
        }
    }
</style>

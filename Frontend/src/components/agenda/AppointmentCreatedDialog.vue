<script setup>
import { onMounted, onUnmounted } from "vue";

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
        <div class="created-backdrop" @mousedown.self="emit('close')">
            <div class="created-dialog"
                 role="dialog"
                 aria-modal="true"
                 aria-labelledby="created-dialog-title">
                <span class="created-dialog__icon material-symbols-rounded" aria-hidden="true">check</span>

                <h2 id="created-dialog-title" class="created-dialog__title">Cita agendada</h2>

                <p class="created-dialog__text">
                    La cita se registró correctamente y ya aparece en la agenda del día.
                </p>

                <button type="button" class="pill-btn pill-btn--primary created-dialog__action" @click="emit('close')">
                    Volver a la agenda
                </button>
            </div>
        </div>
    </Teleport>
</template>

<style scoped>
    .created-backdrop {
        position: fixed;
        inset: 0;
        z-index: 70;
        display: grid;
        place-items: center;
        padding: 1rem;
        background-color: color-mix(in srgb, var(--palette-ink) 42%, transparent);
        backdrop-filter: blur(4px);
        -webkit-backdrop-filter: blur(4px);
        animation: created-fade 0.2s ease both;
    }

    .created-dialog {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        gap: 0.85rem;
        width: min(400px, 100%);
        padding: 2.2rem 1.6rem 1.6rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-card);
        background-color: var(--bg-surface);
        box-shadow: 0 24px 60px color-mix(in srgb, var(--palette-ink) 30%, transparent);
        text-align: center;
        animation: created-rise 0.24s cubic-bezier(0.22, 0.61, 0.36, 1) both;
    }

    .created-dialog__icon {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 76px;
        height: 76px;
        border-radius: var(--radius-pill);
        background-color: var(--accent-primary);
        color: var(--on-accent);
        font-size: 42px;
        font-variation-settings: "FILL" 0, "wght" 550, "GRAD" 0, "opsz" 40;
    }

    .created-dialog__title {
        margin: 0;
        font-size: 1.6rem;
        font-weight: 700;
        line-height: 1.15;
    }

    .created-dialog__text {
        margin: 0;
        max-width: 30ch;
        color: var(--text-secondary);
        font-size: 0.9rem;
        line-height: 1.5;
    }

    .created-dialog__action {
        width: 100%;
        margin-top: 0.35rem;
    }

    @keyframes created-fade {
        from {
            opacity: 0;
        }

        to {
            opacity: 1;
        }
    }

    @keyframes created-rise {
        from {
            opacity: 0;
            transform: translateY(12px) scale(0.98);
        }

        to {
            opacity: 1;
            transform: none;
        }
    }

    @media (prefers-reduced-motion: reduce) {
        .created-backdrop,
        .created-dialog {
            animation: none;
        }
    }
</style>

<script setup>
import { onMounted, onUnmounted } from "vue";

const props = defineProps({
    title: {
        type: String,
        default: "Guardado correctamente"
    },
    message: {
        type: String,
        default: "El registro se guardó correctamente."
    },
    actionLabel: {
        type: String,
        default: "Entendido"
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
        <div class="success-backdrop" @mousedown.self="emit('close')">
            <div class="success-dialog"
                 role="dialog"
                 aria-modal="true"
                 aria-labelledby="success-dialog-title">
                <span class="success-dialog__icon material-symbols-rounded" aria-hidden="true">check</span>

                <h2 id="success-dialog-title" class="success-dialog__title">{{ props.title }}</h2>

                <p class="success-dialog__text">{{ props.message }}</p>

                <button type="button" class="pill-btn pill-btn--primary success-dialog__action" @click="emit('close')">
                    {{ props.actionLabel }}
                </button>
            </div>
        </div>
    </Teleport>
</template>

<style scoped>
    .success-backdrop {
        position: fixed;
        inset: 0;
        z-index: 70;
        display: grid;
        place-items: center;
        padding: 1rem;
        background-color: color-mix(in srgb, var(--palette-ink) 42%, transparent);
        backdrop-filter: blur(4px);
        -webkit-backdrop-filter: blur(4px);
        animation: success-fade 0.2s ease both;
    }

    .success-dialog {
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
        animation: success-rise 0.24s cubic-bezier(0.22, 0.61, 0.36, 1) both;
    }

    .success-dialog__icon {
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

    .success-dialog__title {
        margin: 0;
        font-size: 1.6rem;
        font-weight: 700;
        line-height: 1.15;
    }

    .success-dialog__text {
        margin: 0;
        max-width: 30ch;
        color: var(--text-secondary);
        font-size: 0.9rem;
        line-height: 1.5;
    }

    .success-dialog__action {
        width: 100%;
        margin-top: 0.35rem;
    }

    @keyframes success-fade {
        from {
            opacity: 0;
        }

        to {
            opacity: 1;
        }
    }

    @keyframes success-rise {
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
        .success-backdrop,
        .success-dialog {
            animation: none;
        }
    }
</style>

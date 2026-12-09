<script setup>
import { onMounted, onUnmounted } from "vue";

const props = defineProps({
    items: {
        type: Array,
        required: true
    }
});

const emit = defineEmits(["close", "confirm"]);

let previousOverflow = "";

function handleKeydown(event) {
    if (event.key === "Escape") {
        emit("close");
    }
}

onMounted(() => {
    previousOverflow = document.body.style.overflow;
    document.body.style.overflow = "hidden";
    window.addEventListener("keydown", handleKeydown);
});

onUnmounted(() => {
    document.body.style.overflow = previousOverflow;
    window.removeEventListener("keydown", handleKeydown);
});
</script>

<template>
    <div class="stock-overlay" role="presentation" @click.self="emit('close')">
        <section class="stock-modal surface-card"
                 role="dialog"
                 aria-modal="true"
                 aria-labelledby="stock-modal-title">
            <header class="stock-head">
                <span class="stock-icon material-symbols-rounded" aria-hidden="true">inventory_2</span>

                <div class="stock-heading">
                    <span class="stock-kicker">Inventario</span>
                    <h3 id="stock-modal-title">Stock bajo</h3>
                    <p>{{ props.items.length }} insumos por debajo del mínimo.</p>
                </div>

                <button type="button"
                        class="stock-close"
                        aria-label="Cerrar"
                        @click="emit('close')">
                    <span class="material-symbols-rounded" aria-hidden="true">close</span>
                </button>
            </header>

            <ul class="stock-list">
                <li v-for="item in props.items" :key="item.id" class="stock-row">
                    <div class="stock-info">
                        <strong>{{ item.name }}</strong>
                        <span>{{ item.category }}</span>
                    </div>

                    <div class="stock-figures">
                        <span class="stock-count">
                            <b>{{ item.stock }}</b> / {{ item.minimum }}
                        </span>
                        <span :class="['stock-flag', item.stock <= 2 ? 'stock-flag--critical' : 'stock-flag--low']">
                            {{ item.stock <= 2 ? "Crítico" : "Bajo" }}
                        </span>
                    </div>
                </li>
            </ul>

            <footer class="stock-actions">
                <button type="button" class="pill-btn stock-btn" @click="emit('close')">
                    Seguir después
                </button>
                <button type="button" class="pill-btn pill-btn--primary stock-btn" @click="emit('confirm')">
                    Ir a reponer
                </button>
            </footer>
        </section>
    </div>
</template>

<style scoped>
    .stock-overlay {
        position: fixed;
        inset: 0;
        z-index: 90;
        display: grid;
        place-items: center;
        padding: 1rem;
        background-color: color-mix(in srgb, var(--palette-ink) 48%, transparent);
        backdrop-filter: blur(4px);
        -webkit-backdrop-filter: blur(4px);
    }

    .stock-modal {
        width: min(480px, 100%);
        max-height: calc(100dvh - 2rem);
        overflow-y: auto;
        padding: 1.25rem;
        background-color: var(--bg-surface);
        animation: stock-in 0.18s ease-out;
    }

    .stock-head {
        display: flex;
        align-items: flex-start;
        gap: 0.75rem;
        margin-bottom: 1rem;
    }

    .stock-icon {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 42px;
        height: 42px;
        flex-shrink: 0;
        border-radius: 50%;
        background-color: var(--tone-sand);
        color: var(--tone-ink);
    }

    .stock-heading {
        flex: 1;
        min-width: 0;
    }

    .stock-kicker {
        display: block;
        margin-bottom: 0.1rem;
        color: var(--accent-secondary);
        font-size: 0.72rem;
        font-weight: 700;
        letter-spacing: 0.05em;
        text-transform: uppercase;
    }

    .stock-heading h3 {
        font-size: 1.3rem;
        line-height: 1.2;
    }

    .stock-heading p {
        margin-top: 0.25rem;
        color: var(--text-secondary);
        font-size: 0.84rem;
    }

    .stock-close {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 32px;
        height: 32px;
        flex-shrink: 0;
        padding: 0;
        border: none;
        border-radius: var(--radius-pill);
        background-color: var(--bg-elevated);
        color: var(--text-primary);
        cursor: pointer;
        transition: background-color 0.16s ease, color 0.16s ease;
    }

    .stock-close:hover {
        background-color: var(--accent-primary);
        color: var(--on-accent);
    }

    .stock-close .material-symbols-rounded {
        font-size: 18px;
    }

    .stock-list {
        display: flex;
        flex-direction: column;
        gap: 0.45rem;
        margin: 0;
        padding: 0;
        list-style: none;
    }

    .stock-row {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 0.75rem;
        padding: 0.55rem 0.75rem;
        border: 1px solid var(--border-subtle);
        border-radius: var(--radius-control);
        background-color: color-mix(in srgb, var(--bg-elevated) 46%, transparent);
    }

    .stock-info {
        display: flex;
        flex-direction: column;
        gap: 0.1rem;
        min-width: 0;
    }

    .stock-info strong {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        font-size: 0.9rem;
    }

    .stock-info span {
        color: var(--text-secondary);
        font-size: 0.76rem;
    }

    .stock-figures {
        display: flex;
        align-items: center;
        gap: 0.5rem;
        flex-shrink: 0;
    }

    .stock-count {
        color: var(--text-secondary);
        font-size: 0.8rem;
        font-variant-numeric: tabular-nums;
    }

    .stock-count b {
        color: var(--text-primary);
        font-size: 0.92rem;
    }

    .stock-flag {
        padding: 0.2rem 0.55rem;
        border-radius: var(--radius-pill);
        color: var(--tone-ink);
        font-size: 0.7rem;
        font-weight: 700;
        white-space: nowrap;
    }

    .stock-flag--critical {
        background-color: var(--tone-gold);
    }

    .stock-flag--low {
        background-color: var(--tone-sand);
    }

    .stock-actions {
        display: flex;
        gap: 0.5rem;
        margin-top: 1rem;
    }

    .stock-btn {
        flex: 1;
        font-size: 0.85rem;
    }

    @keyframes stock-in {
        from {
            opacity: 0;
            transform: translateY(8px) scale(0.98);
        }
        to {
            opacity: 1;
            transform: translateY(0) scale(1);
        }
    }

    @media (max-width: 420px) {
        .stock-actions {
            flex-direction: column-reverse;
        }
    }

    @media (prefers-reduced-motion: reduce) {
        .stock-modal {
            animation: none;
        }
    }
</style>

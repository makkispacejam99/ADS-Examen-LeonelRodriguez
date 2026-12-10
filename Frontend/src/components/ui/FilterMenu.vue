<script setup>
import { computed, onMounted, onUnmounted, ref } from "vue";

const props = defineProps({
    label: {
        type: String,
        default: "Filtros"
    },
    options: {
        type: Array,
        default: () => []
    },
    modelValue: {
        type: Array,
        default: () => []
    },
    sortOptions: {
        type: Array,
        default: () => []
    },
    sortValue: {
        type: String,
        default: ""
    },
    allLabel: {
        type: String,
        default: "Todas"
    }
});

const emit = defineEmits(["update:modelValue", "update:sortValue", "reset"]);

const isOpen = ref(false);
const root = ref(null);

const activeCount = computed(() => props.modelValue.length);

// Revisa si el clic ocurrió fuera del menú para cerrarlo.
function handleDocumentClick(event) {
    if (isOpen.value && root.value && !root.value.contains(event.target)) {
        isOpen.value = false;
    }
}

function handleKeydown(event) {
    if (event.key === "Escape") {
        isOpen.value = false;
    }
}

// Agrega o quita una opción del filtro activo.
function toggleOption(value) {
    const next = props.modelValue.includes(value)
        ? props.modelValue.filter((item) => item !== value)
        : [...props.modelValue, value];

    emit("update:modelValue", next);
}

function selectAll() {
    emit("update:modelValue", []);
}

function changeSort(value) {
    emit("update:sortValue", value);
}

function clearAll() {
    emit("update:modelValue", []);
    emit("reset");
}

onMounted(() => {
    document.addEventListener("click", handleDocumentClick);
    document.addEventListener("keydown", handleKeydown);
});

onUnmounted(() => {
    document.removeEventListener("click", handleDocumentClick);
    document.removeEventListener("keydown", handleKeydown);
});
</script>

<template>
    <div ref="root" class="filter-menu">
        <button type="button"
                class="filter-menu__trigger"
                :class="{ 'filter-menu__trigger--on': activeCount > 0 }"
                :aria-expanded="isOpen"
                @click="isOpen = !isOpen">
            <span class="material-symbols-rounded" aria-hidden="true">tune</span>
            {{ props.label }}
            <span v-if="activeCount" class="filter-menu__badge">{{ activeCount }}</span>
        </button>

        <div v-if="isOpen" class="filter-menu__panel" role="group" :aria-label="props.label">
            <div v-if="props.options.length" class="filter-menu__block">
                <p class="filter-menu__title">Mostrar</p>

                <label class="filter-menu__option">
                    <input type="checkbox" :checked="!activeCount" @change="selectAll" />
                    <span>{{ props.allLabel }}</span>
                </label>

                <label v-for="option in props.options" :key="option.value" class="filter-menu__option">
                    <input type="checkbox"
                           :checked="props.modelValue.includes(option.value)"
                           @change="toggleOption(option.value)" />
                    <span>{{ option.label }}</span>
                </label>
            </div>

            <div v-if="props.sortOptions.length" class="filter-menu__block">
                <p class="filter-menu__title">Ordenar</p>

                <label v-for="option in props.sortOptions" :key="option.value" class="filter-menu__option">
                    <input type="radio"
                           name="filter-menu-sort"
                           :checked="props.sortValue === option.value"
                           @change="changeSort(option.value)" />
                    <span>{{ option.label }}</span>
                </label>
            </div>

            <button type="button" class="filter-menu__reset" @click="clearAll">
                Limpiar filtros
            </button>
        </div>
    </div>
</template>

<style scoped>
    .filter-menu {
        position: relative;
    }

    .filter-menu__trigger {
        display: inline-flex;
        align-items: center;
        gap: 0.35rem;
        padding: 0.45rem 0.9rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-pill);
        background-color: var(--glass-bg);
        box-shadow: var(--card-shadow);
        color: var(--text-secondary);
        font-family: var(--font-sans);
        font-size: 0.84rem;
        font-weight: 600;
        white-space: nowrap;
        cursor: pointer;
        transition: color 0.18s ease, border-color 0.18s ease;
    }

    .filter-menu__trigger:hover {
        color: var(--text-primary);
    }

    .filter-menu__trigger--on {
        border-color: color-mix(in srgb, var(--accent-primary) 65%, transparent);
        color: var(--text-primary);
    }

    .filter-menu__trigger .material-symbols-rounded {
        font-size: 18px;
    }

    .filter-menu__badge {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        min-width: 18px;
        height: 18px;
        padding: 0 0.3rem;
        border-radius: var(--radius-pill);
        background-color: var(--accent-primary);
        color: var(--on-accent);
        font-size: 0.68rem;
        font-weight: 700;
    }

    .filter-menu__panel {
        position: absolute;
        top: calc(100% + 0.4rem);
        right: 0;
        z-index: 30;
        display: flex;
        flex-direction: column;
        gap: 0.7rem;
        width: min(260px, calc(100vw - 2rem));
        max-height: 60vh;
        overflow-y: auto;
        padding: 0.85rem 0.95rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-card);
        background-color: var(--bg-surface);
        box-shadow: 0 18px 40px color-mix(in srgb, var(--palette-ink) 22%, transparent);
    }

    .filter-menu__block {
        display: flex;
        flex-direction: column;
        gap: 0.35rem;
    }

    .filter-menu__title {
        font-size: 0.66rem;
        font-weight: 700;
        letter-spacing: 0.06em;
        text-transform: uppercase;
        color: var(--text-secondary);
    }

    .filter-menu__option {
        display: flex;
        align-items: center;
        gap: 0.5rem;
        padding: 0.2rem 0;
        font-size: 0.84rem;
        color: var(--text-primary);
        cursor: pointer;
    }

    .filter-menu__option input {
        width: 15px;
        height: 15px;
        margin: 0;
        accent-color: var(--accent-primary);
    }

    .filter-menu__reset {
        padding: 0.4rem 0.6rem;
        border: none;
        border-radius: var(--radius-pill);
        background-color: var(--bg-elevated);
        color: var(--text-secondary);
        font-family: var(--font-sans);
        font-size: 0.78rem;
        font-weight: 600;
        cursor: pointer;
    }

    .filter-menu__reset:hover {
        color: var(--text-primary);
    }
</style>

<script setup>
import { onMounted, onUnmounted, ref } from "vue";
import { findServiceSuggestions } from "../../services/catalogService";

const props = defineProps({
    modelValue: {
        type: String,
        default: ""
    },
    placeholder: {
        type: String,
        default: "Buscar turno o servicio..."
    }
});

const emit = defineEmits(["update:modelValue", "select"]);

const rootElement = ref(null);
const suggestions = ref([]);
const isPanelOpen = ref(false);
const isTyping = ref(false);
const activeIndex = ref(-1);

let searchTimerId = null;
let typingTimerId = null;
let lastTerm = "";

function requestSuggestions(term) {
    window.clearTimeout(searchTimerId);
    lastTerm = term;

    if (term.trim().length < 2) {
        suggestions.value = [];
        isPanelOpen.value = false;
        return;
    }

    searchTimerId = window.setTimeout(async () => {
        try {
            const found = await findServiceSuggestions(term);
            if (lastTerm !== term) {
                return;
            }
            suggestions.value = found;
            isPanelOpen.value = found.length > 0;
            activeIndex.value = -1;
        } catch {
            suggestions.value = [];
            isPanelOpen.value = false;
        }
    }, 160);
}

function handleInput(event) {
    const value = event.target.value;
    emit("update:modelValue", value);
    requestSuggestions(value);

    isTyping.value = false;
    window.clearTimeout(typingTimerId);
    window.requestAnimationFrame(() => {
        isTyping.value = true;
        typingTimerId = window.setTimeout(() => {
            isTyping.value = false;
        }, 380);
    });
}

function applySuggestion(suggestion) {
    emit("update:modelValue", suggestion.name);
    emit("select", suggestion);
    suggestions.value = [];
    isPanelOpen.value = false;
    activeIndex.value = -1;
}

function clearSearch() {
    emit("update:modelValue", "");
    suggestions.value = [];
    isPanelOpen.value = false;
    activeIndex.value = -1;
}

function handleKeydown(event) {
    if (event.key === "Escape") {
        isPanelOpen.value = false;
        activeIndex.value = -1;
        return;
    }

    if (!isPanelOpen.value && ["ArrowDown", "ArrowUp"].includes(event.key)) {
        requestSuggestions(props.modelValue);
        return;
    }

    if (event.key === "ArrowDown") {
        event.preventDefault();
        activeIndex.value = (activeIndex.value + 1) % suggestions.value.length;
    }

    if (event.key === "ArrowUp") {
        event.preventDefault();
        activeIndex.value =
            (activeIndex.value - 1 + suggestions.value.length) % suggestions.value.length;
    }

    if (event.key === "Enter" && activeIndex.value >= 0) {
        event.preventDefault();
        applySuggestion(suggestions.value[activeIndex.value]);
    }
}

function closePanel() {
    window.setTimeout(() => {
        isPanelOpen.value = false;
        activeIndex.value = -1;
    }, 120);
}

function reopenPanel() {
    if (props.modelValue.trim().length >= 2 && suggestions.value.length) {
        isPanelOpen.value = true;
    }
}

function handleOutsidePointer(event) {
    if (rootElement.value && !rootElement.value.contains(event.target)) {
        isPanelOpen.value = false;
        activeIndex.value = -1;
    }
}

onMounted(() => {
    window.addEventListener("pointerdown", handleOutsidePointer);
});

onUnmounted(() => {
    window.clearTimeout(searchTimerId);
    window.clearTimeout(typingTimerId);
    window.removeEventListener("pointerdown", handleOutsidePointer);
});
</script>

<template>
    <div ref="rootElement"
         class="agenda-search"
         :class="{ 'agenda-search--typing': isTyping }">
        <div class="agenda-search__box">
            <span class="material-symbols-rounded agenda-search__icon" aria-hidden="true">search</span>

            <input :value="props.modelValue"
                   type="text"
                   class="agenda-search__input"
                   :placeholder="placeholder"
                   :aria-label="placeholder"
                   role="combobox"
                   aria-autocomplete="list"
                   :aria-expanded="isPanelOpen"
                   @input="handleInput"
                   @keydown="handleKeydown"
                   @focus="reopenPanel"
                   @blur="closePanel" />

            <button v-if="props.modelValue"
                    type="button"
                    class="agenda-search__clear"
                    aria-label="Limpiar búsqueda"
                    title="Limpiar"
                    @click="clearSearch">
                <span class="material-symbols-rounded" aria-hidden="true">close</span>
            </button>
        </div>

        <Transition name="suggest">
            <ul v-if="isPanelOpen" class="agenda-search__panel" role="listbox">
                <li class="agenda-search__title" aria-hidden="true">Sugerencias</li>

                <li v-for="(suggestion, index) in suggestions" :key="suggestion.id" role="none">
                    <button type="button"
                            role="option"
                            class="agenda-search__option"
                            :class="{ 'is-active': activeIndex === index }"
                            :aria-selected="activeIndex === index"
                            @mousedown.prevent="applySuggestion(suggestion)"
                            @mouseenter="activeIndex = index">
                        <span class="agenda-search__option-name">{{ suggestion.name }}</span>
                        <span v-if="suggestion.group" class="agenda-search__option-group">
                            {{ suggestion.group }}
                        </span>
                    </button>
                </li>
            </ul>
        </Transition>
    </div>
</template>

<style scoped>
    .agenda-search {
        position: relative;
        width: clamp(200px, 23vw, 290px);
        max-width: 100%;
    }

    .agenda-search__box {
        display: flex;
        align-items: center;
        gap: 0.45rem;
        padding: 0.42rem 0.6rem 0.42rem 0.9rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-pill);
        background-color: var(--glass-bg);
        box-shadow: var(--card-shadow);
        color: var(--text-secondary);
        backdrop-filter: blur(14px) saturate(140%);
        -webkit-backdrop-filter: blur(14px) saturate(140%);
        transition: border-color 0.22s ease, box-shadow 0.22s ease, background-color 0.22s ease;
    }

    .agenda-search__box:focus-within {
        border-color: color-mix(in srgb, var(--accent-primary) 70%, transparent);
        background-color: color-mix(in srgb, var(--bg-surface) 78%, transparent);
        box-shadow:
            0 0 0 3px color-mix(in srgb, var(--accent-primary) 22%, transparent),
            var(--card-shadow);
    }

    .agenda-search__icon {
        font-size: 20px;
        transition: color 0.22s ease, transform 0.22s ease;
    }

    .agenda-search--typing .agenda-search__icon {
        color: var(--accent-primary);
        animation: search-icon-pop 0.36s ease;
    }

    .agenda-search__input {
        flex: 1;
        min-width: 0;
        border: none;
        background: transparent;
        color: var(--text-primary);
        font-family: var(--font-sans);
        font-size: 0.86rem;
        outline: none;
        caret-color: var(--accent-primary);
    }

    .agenda-search__input::placeholder {
        color: var(--text-secondary);
        transition: opacity 0.2s ease;
    }

    .agenda-search__input:focus::placeholder {
        opacity: 0.55;
    }

    .agenda-search__clear {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 26px;
        height: 26px;
        flex-shrink: 0;
        padding: 0;
        border: none;
        border-radius: var(--radius-pill);
        background-color: var(--bg-elevated);
        color: var(--text-primary);
        cursor: pointer;
        transition: background-color 0.16s ease, color 0.16s ease;
    }

    .agenda-search__clear:hover {
        background-color: var(--accent-primary);
        color: var(--on-accent);
    }

    .agenda-search__clear .material-symbols-rounded {
        font-size: 16px;
    }

    .agenda-search__panel {
        position: absolute;
        top: calc(100% + 0.45rem);
        right: 0;
        left: 0;
        z-index: 30;
        margin: 0;
        padding: 0.35rem;
        list-style: none;
        border: 1px solid var(--glass-border);
        border-radius: 20px;
        background-color: color-mix(in srgb, var(--surface-card) 90%, transparent);
        box-shadow: var(--glass-shadow);
        backdrop-filter: blur(18px) saturate(160%);
        -webkit-backdrop-filter: blur(18px) saturate(160%);
    }

    .agenda-search__title {
        padding: 0.3rem 0.65rem 0.25rem;
        font-size: 0.68rem;
        font-weight: 700;
        letter-spacing: 0.08em;
        text-transform: uppercase;
        color: var(--text-secondary);
    }

    .agenda-search__option {
        display: flex;
        flex-direction: column;
        align-items: flex-start;
        width: 100%;
        padding: 0.45rem 0.65rem;
        border: none;
        border-radius: 14px;
        background-color: transparent;
        color: var(--text-primary);
        font-family: var(--font-sans);
        text-align: left;
        cursor: pointer;
        transition: background-color 0.16s ease, transform 0.16s ease;
    }

    .agenda-search__option.is-active,
    .agenda-search__option:hover {
        background-color: color-mix(in srgb, var(--accent-primary) 24%, transparent);
        transform: translateX(2px);
    }

    .agenda-search__option-name {
        font-family: var(--font-display);
        font-style: italic;
        font-size: 0.92rem;
        font-weight: 600;
    }

    .agenda-search__option-group {
        font-size: 0.72rem;
        color: var(--text-secondary);
    }

    .suggest-enter-active,
    .suggest-leave-active {
        transition: opacity 0.18s ease, transform 0.24s cubic-bezier(0.22, 0.61, 0.36, 1);
    }

    .suggest-enter-from,
    .suggest-leave-to {
        opacity: 0;
        transform: translateY(-6px) scale(0.98);
    }

    @keyframes search-icon-pop {
        0% {
            transform: scale(1) rotate(0deg);
        }

        45% {
            transform: scale(1.18) rotate(-8deg);
        }

        100% {
            transform: scale(1) rotate(0deg);
        }
    }

    @media (max-width: 640px) {
        .agenda-search {
            width: 100%;
        }
    }

    @media (prefers-reduced-motion: reduce) {
        .agenda-search--typing .agenda-search__icon,
        .suggest-enter-active,
        .suggest-leave-active {
            animation: none;
            transition: none;
        }
    }
</style>

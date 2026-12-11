<script setup>
import { computed, onMounted, onUnmounted, ref } from "vue";
import { usePanelPosition } from "../../composables/usePanelPosition";

defineOptions({ inheritAttrs: false });

const props = defineProps({
    modelValue: {
        type: String,
        default: ""
    },
    options: {
        type: Array,
        default: () => []
    },
    placeholder: {
        type: String,
        default: "Elegí una opción"
    },
    disabled: {
        type: Boolean,
        default: false
    },
    id: {
        type: String,
        default: undefined
    }
});

const emit = defineEmits(["update:modelValue", "change"]);

const isOpen = ref(false);
const root = ref(null);
const trigger = ref(null);
const panel = ref(null);
const { panelStyle, refreshPosition } = usePanelPosition({
    isOpen,
    trigger,
    panel,
    matchWidth: true
});

const selectedLabel = computed(() => {
    const found = props.options.find((option) => String(option.value) === String(props.modelValue));
    return found ? found.label : props.placeholder;
});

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

function toggle() {
    if (!props.disabled) {
        isOpen.value = !isOpen.value;
        refreshPosition();
    }
}

function choose(value) {
    emit("update:modelValue", String(value));
    emit("change", String(value));
    isOpen.value = false;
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
    <div ref="root" class="cfield" :class="{ 'cfield--open': isOpen }">
        <button :id="props.id"
                ref="trigger"
                type="button"
                class="cfield__trigger"
                v-bind="$attrs"
                :disabled="props.disabled"
                :aria-expanded="isOpen"
                aria-haspopup="listbox"
                @click="toggle">
            <span class="cfield__value" :class="{ 'cfield__value--empty': !props.modelValue }">
                {{ selectedLabel }}
            </span>
            <span class="material-symbols-rounded cfield__chevron" aria-hidden="true">expand_more</span>
        </button>

        <Teleport to="body">
            <ul v-if="isOpen" ref="panel" class="cfield__panel" role="listbox" :style="panelStyle">
                <li v-for="option in props.options" :key="option.value">
                    <button type="button"
                            class="cfield__option"
                            :class="{ 'cfield__option--active': String(props.modelValue) === String(option.value) }"
                            role="option"
                            :aria-selected="String(props.modelValue) === String(option.value)"
                            @click="choose(option.value)">
                        <span>{{ option.label }}</span>
                        <span v-if="String(props.modelValue) === String(option.value)"
                              class="material-symbols-rounded"
                              aria-hidden="true">check</span>
                    </button>
                </li>

                <li v-if="!props.options.length" class="cfield__empty">Sin opciones disponibles.</li>
            </ul>
        </Teleport>
    </div>
</template>

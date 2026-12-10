<script setup>
import { computed, onMounted, onUnmounted, ref } from "vue";

const props = defineProps({
    modelValue: {
        type: String,
        default: ""
    },
    placeholder: {
        type: String,
        default: "Elegí una hora"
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

const emit = defineEmits(["update:modelValue"]);

const HOURS = Array.from({ length: 24 }, (_, index) => String(index).padStart(2, "0"));
const BASE_MINUTES = Array.from({ length: 12 }, (_, index) => String(index * 5).padStart(2, "0"));

const isOpen = ref(false);
const root = ref(null);

const currentHour = computed(() => {
    const [hour] = (props.modelValue || "").split(":");
    return HOURS.includes(hour) ? hour : "";
});

const currentMinute = computed(() => {
    const [, minute] = (props.modelValue || "").split(":");
    return minute ?? "";
});

// Incluye el minuto guardado aunque no sea múltiplo de cinco.
const minutes = computed(() => {
    const list = [...BASE_MINUTES];

    if (currentMinute.value && !list.includes(currentMinute.value)) {
        list.push(currentMinute.value);
        list.sort();
    }

    return list;
});

const displayLabel = computed(() => props.modelValue || props.placeholder);

function toggle() {
    if (!props.disabled) {
        isOpen.value = !isOpen.value;
    }
}

// Cambia la hora y conserva los minutos elegidos.
function pickHour(hour) {
    const minute = currentMinute.value || "00";
    emit("update:modelValue", `${hour}:${minute}`);
}

// Cambia los minutos y cierra la lista.
function pickMinute(minute) {
    const hour = currentHour.value || "09";
    emit("update:modelValue", `${hour}:${minute}`);
    isOpen.value = false;
}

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
                type="button"
                class="cfield__trigger"
                :disabled="props.disabled"
                :aria-expanded="isOpen"
                aria-haspopup="dialog"
                :aria-label="`Hora: ${displayLabel}`"
                @click="toggle">
            <span class="cfield__value" :class="{ 'cfield__value--empty': !props.modelValue }">
                {{ displayLabel }}
            </span>
            <span class="material-symbols-rounded cfield__chevron" aria-hidden="true">schedule</span>
        </button>

        <div v-if="isOpen" class="ctime__panel" role="dialog" aria-label="Elegir hora">
            <div class="ctime__col">
                <span class="ctime__col-title">Hora</span>
                <button v-for="hour in HOURS"
                        :key="hour"
                        type="button"
                        class="ctime__cell"
                        :class="{ 'ctime__cell--active': hour === currentHour }"
                        @click="pickHour(hour)">
                    {{ hour }}
                </button>
            </div>

            <div class="ctime__col">
                <span class="ctime__col-title">Min</span>
                <button v-for="minute in minutes"
                        :key="minute"
                        type="button"
                        class="ctime__cell"
                        :class="{ 'ctime__cell--active': minute === currentMinute }"
                        @click="pickMinute(minute)">
                    {{ minute }}
                </button>
            </div>
        </div>
    </div>
</template>

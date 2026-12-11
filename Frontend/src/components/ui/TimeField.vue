<script setup>
import { computed, onMounted, onUnmounted, ref } from "vue";
import { formatTime12h } from "../../data/time";
import { usePanelPosition } from "../../composables/usePanelPosition";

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
    isTimeDisabled: {
        type: Function,
        default: null
    },
    id: {
        type: String,
        default: undefined
    }
});

const emit = defineEmits(["update:modelValue"]);

const HOURS = Array.from({ length: 24 }, (_, index) => String(index).padStart(2, "0"));
const HOURS12 = Array.from({ length: 12 }, (_, index) => String(index + 1).padStart(2, "0"));
const PERIODS = ["AM", "PM"];
const BASE_MINUTES = Array.from({ length: 12 }, (_, index) => String(index * 5).padStart(2, "0"));

const isOpen = ref(false);
const root = ref(null);
const trigger = ref(null);
const panel = ref(null);
const { panelStyle, refreshPosition } = usePanelPosition({
    isOpen,
    trigger,
    panel,
    width: 236
});

const currentHour = computed(() => {
    const [hour] = (props.modelValue || "").split(":");
    return HOURS.includes(hour) ? hour : "";
});

const currentMinute = computed(() => {
    const [, minute] = (props.modelValue || "").split(":");
    return minute ?? "";
});

const currentPeriod = computed(() => {
    if (!currentHour.value) {
        return "AM";
    }

    return Number(currentHour.value) >= 12 ? "PM" : "AM";
});

const currentHour12 = computed(() => {
    if (!currentHour.value) {
        return "";
    }

    const hour = Number(currentHour.value) % 12;
    return String(hour === 0 ? 12 : hour).padStart(2, "0");
});

const minutes = computed(() => {
    const list = [...BASE_MINUTES];

    if (currentMinute.value && !list.includes(currentMinute.value)) {
        list.push(currentMinute.value);
        list.sort();
    }

    return list;
});

const displayLabel = computed(() => formatTime12h(props.modelValue) || props.placeholder);

function toHour24(hour12, period) {
    const base = Number(hour12) % 12;
    return period === "PM" ? base + 12 : base;
}

function emitTime(hour24, minute) {
    emit("update:modelValue", `${String(hour24).padStart(2, "0")}:${minute}`);
}

function toggle() {
    if (!props.disabled) {
        isOpen.value = !isOpen.value;
        refreshPosition();
    }
}

function isDisabledTime(hour24, minute) {
    if (!props.isTimeDisabled) {
        return false;
    }

    return props.isTimeDisabled(`${String(hour24).padStart(2, "0")}:${minute}`);
}

function isHourDisabled(hour12) {
    if (!props.isTimeDisabled) {
        return false;
    }

    return isDisabledTime(toHour24(hour12, currentPeriod.value), currentMinute.value || "00");
}

function isMinuteDisabled(minute) {
    if (!props.isTimeDisabled) {
        return false;
    }

    return isDisabledTime(toHour24(currentHour12.value || "09", currentPeriod.value), minute);
}

function isPeriodDisabled(period) {
    if (!props.isTimeDisabled) {
        return false;
    }

    return isDisabledTime(toHour24(currentHour12.value || "09", period), currentMinute.value || "00");
}

function hasFreeTime() {
    if (!props.isTimeDisabled) {
        return true;
    }

    for (let hour = 0; hour < 24; hour += 1) {
        for (let minute = 0; minute < 60; minute += 5) {
            if (!isDisabledTime(hour, String(minute).padStart(2, "0"))) {
                return true;
            }
        }
    }

    return false;
}

function pickHour(hour12) {
    if (isHourDisabled(hour12)) {
        return;
    }

    emitTime(toHour24(hour12, currentPeriod.value), currentMinute.value || "00");
}

function pickPeriod(period) {
    if (isPeriodDisabled(period)) {
        return;
    }

    emitTime(toHour24(currentHour12.value || "09", period), currentMinute.value || "00");
}

function pickMinute(minute) {
    if (isMinuteDisabled(minute)) {
        return;
    }

    emitTime(toHour24(currentHour12.value || "09", currentPeriod.value), minute);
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
                ref="trigger"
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

        <Teleport to="body">
            <div v-if="isOpen" ref="panel" class="ctime__panel" role="dialog" aria-label="Elegir hora" :style="panelStyle">
                <div class="ctime__col">
                    <span class="ctime__col-title">Hora</span>
                    <button v-for="hour in HOURS12"
                            :key="hour"
                            type="button"
                            class="ctime__cell"
                            :class="{ 'ctime__cell--active': hour === currentHour12 && !isHourDisabled(hour), 'ctime__cell--busy': isHourDisabled(hour) }"
                            :disabled="isHourDisabled(hour)"
                            :title="isHourDisabled(hour) ? 'Horario ocupado por otra cita' : undefined"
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
                            :class="{ 'ctime__cell--active': minute === currentMinute && !isMinuteDisabled(minute), 'ctime__cell--busy': isMinuteDisabled(minute) }"
                            :disabled="isMinuteDisabled(minute)"
                            :title="isMinuteDisabled(minute) ? 'Horario ocupado por otra cita' : undefined"
                            @click="pickMinute(minute)">
                        {{ minute }}
                    </button>
                </div>

                <div class="ctime__col ctime__col--period">
                    <span class="ctime__col-title">am/pm</span>
                    <button v-for="period in PERIODS"
                            :key="period"
                            type="button"
                            class="ctime__cell"
                            :class="{ 'ctime__cell--active': period === currentPeriod && !isPeriodDisabled(period), 'ctime__cell--busy': isPeriodDisabled(period) }"
                            :disabled="isPeriodDisabled(period)"
                            :title="isPeriodDisabled(period) ? 'Horario ocupado por otra cita' : undefined"
                            @click="pickPeriod(period)">
                        {{ period.toLowerCase() }}
                    </button>
                </div>
                <p v-if="props.isTimeDisabled && !hasFreeTime()" class="ctime__note">Todas las horas están ocupadas para este estilista.</p>
                <p v-else-if="props.isTimeDisabled" class="ctime__note">Las horas opacas ya están ocupadas.</p>
            </div>
        </Teleport>
    </div>
</template>

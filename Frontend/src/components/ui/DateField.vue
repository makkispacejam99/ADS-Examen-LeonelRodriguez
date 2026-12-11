<script setup>
import { computed, onMounted, onUnmounted, ref } from "vue";
import { usePanelPosition } from "../../composables/usePanelPosition";

const props = defineProps({
    modelValue: {
        type: String,
        default: ""
    },
    placeholder: {
        type: String,
        default: "Elegí una fecha"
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

const MONTHS = [
    "enero", "febrero", "marzo", "abril", "mayo", "junio",
    "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"
];

const WEEKDAYS = ["L", "M", "X", "J", "V", "S", "D"];

const isOpen = ref(false);
const root = ref(null);
const trigger = ref(null);
const panel = ref(null);
const view = ref(todayParts());
const { panelStyle, refreshPosition } = usePanelPosition({
    isOpen,
    trigger,
    panel,
    width: 286
});

const selected = computed(() => parseIso(props.modelValue));

const displayLabel = computed(() => {
    const parts = selected.value;

    if (!parts) {
        return props.placeholder;
    }

    return new Date(parts.year, parts.month, parts.day).toLocaleDateString("es-HN", {
        weekday: "short",
        day: "numeric",
        month: "short",
        year: "numeric"
    });
});

const monthLabel = computed(() => `${MONTHS[view.value.month]} ${view.value.year}`);

const cells = computed(() => {
    const first = new Date(view.value.year, view.value.month, 1);
    const offset = (first.getDay() + 6) % 7;
    const total = new Date(view.value.year, view.value.month + 1, 0).getDate();
    const list = Array.from({ length: offset }, () => null);

    for (let day = 1; day <= total; day += 1) {
        list.push({ day, iso: toIso(view.value.year, view.value.month, day) });
    }

    return list;
});

const todayIso = computed(() => {
    const now = todayParts();
    return toIso(now.year, now.month, now.day);
});

function todayParts() {
    const now = new Date();
    return { year: now.getFullYear(), month: now.getMonth(), day: now.getDate() };
}

function parseIso(value) {
    const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value || "");
    return match
        ? { year: Number(match[1]), month: Number(match[2]) - 1, day: Number(match[3]) }
        : null;
}

function toIso(year, month, day) {
    return `${year}-${String(month + 1).padStart(2, "0")}-${String(day).padStart(2, "0")}`;
}

function syncView() {
    const parts = selected.value || todayParts();
    view.value = { year: parts.year, month: parts.month };
}

function toggle() {
    if (props.disabled) {
        return;
    }

    if (!isOpen.value) {
        syncView();
    }

    isOpen.value = !isOpen.value;
    refreshPosition();
}

function shiftMonth(delta) {
    const next = new Date(view.value.year, view.value.month + delta, 1);
    view.value = { year: next.getFullYear(), month: next.getMonth() };
}

function pick(iso) {
    emit("update:modelValue", iso);
    isOpen.value = false;
}

function chooseToday() {
    const now = todayParts();
    pick(toIso(now.year, now.month, now.day));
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
                :aria-label="`Fecha: ${displayLabel}`"
                @click="toggle">
            <span class="cfield__value" :class="{ 'cfield__value--empty': !selected }">
                {{ displayLabel }}
            </span>
            <span class="material-symbols-rounded cfield__chevron" aria-hidden="true">calendar_month</span>
        </button>

        <Teleport to="body">
            <div v-if="isOpen" ref="panel" class="cdate__panel" role="dialog" aria-label="Elegir fecha" :style="panelStyle">
                <div class="cdate__head">
                    <span class="cdate__month">{{ monthLabel }}</span>

                    <div class="cdate__nav">
                        <button type="button" aria-label="Mes anterior" @click="shiftMonth(-1)">
                            <span class="material-symbols-rounded" aria-hidden="true">chevron_left</span>
                        </button>
                        <button type="button" aria-label="Mes siguiente" @click="shiftMonth(1)">
                            <span class="material-symbols-rounded" aria-hidden="true">chevron_right</span>
                        </button>
                    </div>
                </div>

                <div class="cdate__grid">
                    <span v-for="day in WEEKDAYS" :key="day" class="cdate__dow">{{ day }}</span>

                    <template v-for="(cell, index) in cells" :key="index">
                        <span v-if="!cell"></span>
                        <button v-else
                                type="button"
                                class="cdate__day"
                                :class="{
                                    'cdate__day--today': cell.iso === todayIso,
                                    'cdate__day--selected': cell.iso === props.modelValue
                                }"
                                @click="pick(cell.iso)">
                            {{ cell.day }}
                        </button>
                    </template>
                </div>

                <div class="cdate__foot">
                    <button type="button" class="cdate__link" @click="isOpen = false">Cerrar</button>
                    <button type="button" class="cdate__link cdate__link--strong" @click="chooseToday">Hoy</button>
                </div>
            </div>
        </Teleport>
    </div>
</template>

<script setup>
import { computed, onMounted, ref, watch } from "vue";
import { SECTION_META } from "../../data/dashboard";
import { formatTime12h } from "../../data/time";
import { canManageClients } from "../../services/authService";
import { cancelAppointment, getAppointments, updateAppointmentStatus } from "../../services/appointmentService";
import AppointmentCancelDialog from "./AppointmentCancelDialog.vue";
import AppointmentCreatedDialog from "./AppointmentCreatedDialog.vue";
import AppointmentForm from "./AppointmentForm.vue";
import DateField from "../ui/DateField.vue";
import SelectField from "../ui/SelectField.vue";

const props = defineProps({
    user: {
        type: Object,
        required: true
    }
});

const emit = defineEmits(["charge-appointment"]);

const STATUSES = ["Programada", "Confirmada", "En proceso", "Completada", "Cancelada"];

const FILTERS = [
    { value: "", label: "Todas" },
    { value: "Programada", label: "Programadas" },
    { value: "Confirmada", label: "Confirmadas" },
    { value: "En proceso", label: "En proceso" },
    { value: "Completada", label: "Completadas" },
    { value: "Cancelada", label: "Canceladas" }
];

const meta = SECTION_META.agenda;

const statusOptions = STATUSES.map((status) => ({ value: status, label: status }));

const currency = new Intl.NumberFormat("es-HN", {
    style: "currency",
    currency: "HNL",
    minimumFractionDigits: 2
});

const isStylist = props.user.role === "Estilista";
const ownStylistId = props.user.stylistId ?? null;
const canCreate = canManageClients(props.user.role);
const canCharge = canManageClients(props.user.role);

const appointments = ref([]);
const selectedDate = ref(toIsoDate(new Date()));
const statusFilter = ref("");
const isLoading = ref(true);
const loadError = ref("");
const actionError = ref("");
const showForm = ref(false);
const busyId = ref(null);
const cancelTarget = ref(null);
const listVersion = ref(0);
const showCreatedNotice = ref(false);

const dateLabel = computed(() => {
    const date = new Date(`${selectedDate.value}T12:00:00`);

    return new Intl.DateTimeFormat("es-HN", {
        weekday: "long",
        day: "numeric",
        month: "long"
    }).format(date);
});

const missingStylist = computed(() => isStylist && !ownStylistId);

const counts = computed(() => {
    const map = { "": appointments.value.length };

    STATUSES.forEach((status) => {
        map[status] = appointments.value.filter((row) => row.status === status).length;
    });

    return map;
});

const visibleRows = computed(() =>
    statusFilter.value
        ? appointments.value.filter((row) => row.status === statusFilter.value)
        : appointments.value
);

function toIsoDate(date) {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");

    return `${year}-${month}-${day}`;
}

function formatTime(value) {
    return formatTime12h(value);
}

function serviceNames(row) {
    return row.details.map((detail) => detail.serviceName).join(" · ");
}

function statusTone(status) {
    return status.toLowerCase().replace(/\s+/g, "-");
}

function shiftDay(offset) {
    const date = new Date(`${selectedDate.value}T12:00:00`);
    date.setDate(date.getDate() + offset);
    selectedDate.value = toIsoDate(date);
}

function goToday() {
    selectedDate.value = toIsoDate(new Date());
}

async function load() {
    if (missingStylist.value) {
        isLoading.value = false;
        return;
    }

    isLoading.value = true;
    loadError.value = "";

    try {
        appointments.value = await getAppointments({
            date: selectedDate.value,
            stylistId: ownStylistId
        });
        listVersion.value += 1;
    } catch (error) {
        appointments.value = [];
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

async function applyStatus(row, status) {
    if (status === row.status) {
        return;
    }

    if (status === "Cancelada") {
        cancelTarget.value = { row, status };
        return;
    }

    await saveStatus(row, status);
}

async function saveStatus(row, status) {
    busyId.value = row.id;
    actionError.value = "";

    try {
        const updated = await updateAppointmentStatus(row.id, status);
        const index = appointments.value.findIndex((item) => item.id === row.id);

        if (index >= 0) {
            appointments.value.splice(index, 1, updated);
        }
    } catch (error) {
        actionError.value = error.message;
    } finally {
        busyId.value = null;
    }
}

async function saveCancellation(cancellation) {
    if (!cancelTarget.value) {
        return;
    }

    const { row } = cancelTarget.value;
    busyId.value = row.id;
    actionError.value = "";

    try {
        await cancelAppointment(row.id, cancellation);
        await load();
        cancelTarget.value = null;
    } catch (error) {
        actionError.value = error.message;
    } finally {
        busyId.value = null;
    }
}

async function handleCreated() {
    showForm.value = false;
    await load();
    showCreatedNotice.value = true;
}

watch(selectedDate, load);

watch(statusFilter, () => {
    listVersion.value += 1;
});

onMounted(load);
</script>

<template>
    <section class="agenda-layout" aria-label="Agenda de citas">
        <header class="agenda-page__head">
            <div class="agenda-page__heading">
                <span class="agenda-page__kicker">Agenda</span>
                <h1>{{ meta.title }}</h1>
                <p class="agenda-page__subtitle">{{ meta.subtitle }}</p>
            </div>

            <button v-if="canCreate"
                    type="button"
                    class="pill-btn pill-btn--primary"
                    @click="showForm = true">
                <span class="material-symbols-rounded" aria-hidden="true">event_available</span>
                Nueva cita
            </button>
        </header>

        <p v-if="missingStylist" class="catalog-state">
            Tu usuario todavía no está ligado a una estilista. Pedile al administrador que lo asocie.
        </p>

        <template v-else>
            <div class="agenda-daybar">
                <span class="agenda-daybar__label">{{ dateLabel }}</span>

                <div class="agenda-daybar__controls">
                    <button type="button"
                            class="catalog-icon-btn agenda-daybar__prev"
                            aria-label="Día anterior"
                            title="Día anterior"
                            @click="shiftDay(-1)">
                        <span class="material-symbols-rounded" aria-hidden="true">chevron_left</span>
                    </button>

                    <div class="agenda-daybar__date">
                        <DateField v-model="selectedDate" id="agenda-date" />
                    </div>

                    <button type="button"
                            class="catalog-icon-btn agenda-daybar__next"
                            aria-label="Día siguiente"
                            title="Día siguiente"
                            @click="shiftDay(1)">
                        <span class="material-symbols-rounded" aria-hidden="true">chevron_right</span>
                    </button>

                    <button type="button" class="pill-btn pill-btn--ghost agenda-daybar__today" @click="goToday">Hoy</button>
                </div>
            </div>

            <div class="agenda-filters" role="group" aria-label="Filtrar por estado">
                <button v-for="filter in FILTERS"
                        :key="filter.value"
                        type="button"
                        class="agenda-filter"
                        :class="{ 'agenda-filter--active': statusFilter === filter.value }"
                        @click="statusFilter = filter.value">
                    {{ filter.label }}
                    <span class="agenda-filter__count">{{ counts[filter.value] }}</span>
                </button>
            </div>

            <p v-if="actionError" class="catalog-alert" role="alert">{{ actionError }}</p>

            <p v-if="isLoading" class="catalog-state">Cargando citas...</p>

            <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
                <p>{{ loadError }}</p>
                <button type="button" class="pill-btn pill-btn--ghost" @click="load">Reintentar</button>
            </div>

            <p v-else-if="!appointments.length" class="catalog-state">
                No hay citas para {{ dateLabel }}.
            </p>

            <p v-else-if="!visibleRows.length" class="catalog-state">
                No hay citas con el estado seleccionado.
            </p>

            <div v-else class="agenda-slots">
                <article v-for="(row, index) in visibleRows"
                         :key="`${row.id}-${listVersion}`"
                         class="agenda-slot catalog-appear"
                         :class="`agenda-slot--${statusTone(row.status)}`"
                         :style="{ animationDelay: `${index * 45}ms` }">
                    <span class="agenda-slot__time">{{ formatTime(row.appointmentDate) }}</span>

                    <div class="agenda-slot__info">
                        <p class="agenda-slot__client">{{ row.clientName }}</p>
                        <p class="agenda-slot__services">{{ serviceNames(row) }}</p>
                        <p class="agenda-slot__meta">
                            {{ row.stylistName }}
                            <template v-if="row.notes"> · {{ row.notes }}</template>
                        </p>
                    </div>

                    <span class="agenda-slot__total">{{ currency.format(row.totalAmount) }}</span>

                    <button v-if="canCharge && row.status !== 'Cancelada' && row.status !== 'Completada'"
                            type="button"
                            class="pill-btn pill-btn--primary agenda-slot__charge"
                            @click="emit('charge-appointment', row)">
                        <span class="material-symbols-rounded" aria-hidden="true">point_of_sale</span>
                        Cobrar
                    </button>

                    <SelectField class="agenda-slot__status"
                                 :class="`agenda-slot__status--${statusTone(row.status)}`"
                                 :model-value="row.status"
                                 :options="statusOptions"
                                 :disabled="busyId === row.id"
                                 :aria-label="`Estado de la cita de ${row.clientName}`"
                                 @update:model-value="applyStatus(row, $event)" />
                </article>
            </div>
        </template>

        <AppointmentForm v-if="showForm"
                         :date="selectedDate"
                         @close="showForm = false"
                         @created="handleCreated" />

        <AppointmentCancelDialog v-if="cancelTarget"
                                 :appointment="cancelTarget.row"
                                 :busy="busyId === cancelTarget.row.id"
                                 @confirm="saveCancellation($event)"
                                 @cancel="cancelTarget = null" />

        <AppointmentCreatedDialog v-if="showCreatedNotice" @close="showCreatedNotice = false" />
    </section>
</template>

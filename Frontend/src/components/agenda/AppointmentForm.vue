<script setup>
import { computed, onMounted, ref } from "vue";
import { getClients } from "../../services/clientService";
import { getSchedules, getServices, getStylists } from "../../services/catalogService";
import { createAppointment, getAppointments } from "../../services/appointmentService";
import { useStylistAvailability } from "../../composables/useStylistAvailability";
import { formatTime12h } from "../../data/time";
import ClientForm from "../catalog/ClientForm.vue";
import DateField from "../ui/DateField.vue";
import ModalShell from "../ui/ModalShell.vue";
import SelectField from "../ui/SelectField.vue";
import TimeField from "../ui/TimeField.vue";

const props = defineProps({
    date: {
        type: String,
        required: true
    }
});

const emit = defineEmits(["close", "created"]);

const currency = new Intl.NumberFormat("es-HN", {
    style: "currency",
    currency: "HNL",
    minimumFractionDigits: 2
});

const clients = ref([]);
const stylists = ref([]);
const services = ref([]);
const schedules = ref([]);
const dayAppointments = ref([]);
const selectedServiceId = ref("");
const isLoading = ref(true);
const loadError = ref("");
const formError = ref("");
const isSaving = ref(false);
const showClientForm = ref(false);
const form = ref(emptyForm());

const modalTitle = computed(() => (showClientForm.value ? "Nuevo cliente" : "Nueva cita"));

const modalSubtitle = computed(() => (showClientForm.value
    ? "Registralo y seguí con la cita."
    : "Reservá el turno con cliente, estilista y servicios."));

const activeClients = computed(() => clients.value.filter((client) => client.isActive));
const activeServices = computed(() => services.value.filter((service) => service.isActive));

const clientOptions = computed(() =>
    activeClients.value.map((client) => ({ value: String(client.id), label: client.fullName }))
);



const serviceOptions = computed(() =>
    activeServices.value.map((service) => ({
        value: String(service.id),
        label: `${service.name} · ${currency.format(service.price)}`
    }))
);

const pickedServices = computed(() =>
    form.value.services.map((line) => {
        const service = services.value.find((item) => item.id === line.serviceId);

        return {
            serviceId: line.serviceId,
            quantity: line.quantity,
            name: service?.name ?? "",
            price: service?.price ?? 0,
            durationMinutes: service?.durationMinutes ?? 0
        };
    })
);

const baseTotal = computed(() =>
    pickedServices.value.reduce((sum, service) => sum + service.price * service.quantity, 0)
);

const taxTotal = computed(() => Math.round(baseTotal.value * 0.15 * 100) / 100);

const grandTotal = computed(() => Math.round((baseTotal.value + taxTotal.value) * 100) / 100);

const totalMinutes = computed(() =>
    pickedServices.value.reduce((sum, service) => sum + service.durationMinutes * service.quantity, 0)
);

const { selectedDayName, stylistOptions, availableSlots, freeSlots, isFreeTime, isSlotFree } = useStylistAvailability({
    form,
    stylists,
    schedules,
    appointments: dayAppointments,
    totalMinutes
});

const endTime = computed(() => {
    if (!form.value.time || totalMinutes.value <= 0) {
        return "";
    }

    const [hours, minutes] = form.value.time.split(":").map(Number);
    const start = hours * 60 + minutes + totalMinutes.value;
    const endHours = String(Math.floor(start / 60) % 24).padStart(2, "0");
    const endMinutes = String(start % 60).padStart(2, "0");

    return formatTime12h(`${endHours}:${endMinutes}`);
});

function handleClientSaved(client) {
    clients.value = [...clients.value, client];
    form.value.clientId = String(client.id);
    showClientForm.value = false;
}

function closeModal() {
    if (showClientForm.value) {
        showClientForm.value = false;
        return;
    }

    emit("close");
}

function emptyForm() {
    return {
        clientId: "",
        stylistId: "",
        date: props.date,
        time: "09:00",
        notes: "",
        services: []
    };
}

function addService() {
    const serviceId = Number(selectedServiceId.value);

    if (!serviceId || form.value.services.some((line) => line.serviceId === serviceId)) {
        return;
    }

    form.value.services.push({ serviceId, quantity: 1 });
    selectedServiceId.value = "";
}

function changeQuantity(line, delta) {
    const next = line.quantity + delta;

    if (next < 1 || next > 10) {
        return;
    }

    line.quantity = next;
}

function removeService(serviceId) {
    form.value.services = form.value.services.filter((line) => line.serviceId !== serviceId);
}

function validateForm() {
    if (!form.value.clientId) {
        return "Elegí un cliente para la cita.";
    }

    if (!form.value.stylistId) {
        return "Elegí un estilista para la cita.";
    }

    if (!form.value.date || !form.value.time) {
        return "Indicá la fecha y la hora de la cita.";
    }

    if (form.value.stylistId && !isFreeTime(form.value.time)) {
        return "Esa hora ya está ocupada para este estilista. Elegí una hora libre.";
    }

    if (!form.value.services.length) {
        return "Agregá al menos un servicio a la cita.";
    }

    return "";
}

async function loadCatalog() {
    try {
        const [clientList, stylistList, serviceList, scheduleList, appointmentList] = await Promise.all([
            getClients(),
            getStylists(),
            getServices(),
            getSchedules(),
            getAppointments({ date: props.date })
        ]);

        clients.value = clientList;
        stylists.value = stylistList;
        services.value = serviceList;
        schedules.value = scheduleList;
        dayAppointments.value = appointmentList;
    } catch (error) {
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

async function submit() {
    const message = validateForm();

    if (message) {
        formError.value = message;
        return;
    }

    isSaving.value = true;
    formError.value = "";

    try {
        await createAppointment({
            clientId: Number(form.value.clientId),
            stylistId: Number(form.value.stylistId),
            appointmentDate: `${form.value.date}T${form.value.time}:00`,
            notes: form.value.notes.trim(),
            services: form.value.services.map((line) => ({
                serviceId: line.serviceId,
                quantity: line.quantity
            }))
        });

        emit("created");
    } catch (error) {
        formError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}

onMounted(loadCatalog);
</script>

<template>
    <ModalShell :title="modalTitle" :subtitle="modalSubtitle" wide @close="closeModal">
        <ClientForm v-if="showClientForm" @saved="handleClientSaved" @cancel="showClientForm = false" />

        <p v-else-if="isLoading" class="catalog-state">Cargando datos...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
        </div>

        <form v-else class="catalog-form" @submit.prevent="submit">
            <p v-if="formError" class="catalog-form__error" role="alert">{{ formError }}</p>

            <div class="catalog-form__row">
                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="appointment-client">Cliente</label>
                    <div class="appointment-picker">
                        <SelectField id="appointment-client"
                                     v-model="form.clientId"
                                     placeholder="Elegí un cliente"
                                     :options="clientOptions" />
                        <button type="button" class="pill-btn pill-btn--ghost" @click="showClientForm = true">
                            <span class="material-symbols-rounded" aria-hidden="true">person_add</span>
                            Nuevo cliente
                        </button>
                    </div>
                    <span class="catalog-form__hint">
                        Si el cliente no está en la lista, registralo con «Nuevo cliente» sin salir de la cita.
                    </span>
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="appointment-stylist">Estilista</label>
                    <SelectField id="appointment-stylist"
                                 v-model="form.stylistId"
                                 placeholder="Elegí un estilista"
                                 :options="stylistOptions" />
                    <span v-if="!stylistOptions.length" class="catalog-form__hint">
                        Ningún estilista atiende el {{ selectedDayName.toLowerCase() }}. Elegí otra fecha.
                    </span>
                    <span v-else class="catalog-form__hint">
                        Solo aparecen estilistas que atienden el {{ selectedDayName.toLowerCase() }}, con su horario.
                    </span>
                </div>
            </div>

            <div class="catalog-form__row">
                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="appointment-date">Fecha</label>
                    <DateField id="appointment-date" v-model="form.date" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="appointment-time">Hora de inicio</label>
                    <TimeField id="appointment-time" v-model="form.time" :is-time-disabled="form.stylistId ? (time) => !isFreeTime(time) : null" />
                    <div v-if="availableSlots.length" class="appointment-slots">
                        <button v-for="slot in availableSlots"
                                :key="slot"
                                type="button"
                                class="appointment-slot"
                                :class="{ 'appointment-slot--active': form.time === slot && isSlotFree(slot), 'appointment-slot--busy': !isSlotFree(slot) }"
                                :disabled="!isSlotFree(slot)"
                                :title="isSlotFree(slot) ? undefined : 'Horario ocupado por otra cita'"
                                @click="form.time = slot">
                            {{ formatTime12h(slot) }}
                        </button>
                    </div>
                    <span v-else-if="form.stylistId && availableSlots.length && !freeSlots.length" class="catalog-form__hint">
                        Todas las horas de este estilista ya están ocupadas. Elegí otro estilista u otro día.
                    </span>
                    <span v-else-if="form.stylistId" class="catalog-form__hint">
                        El servicio no cabe en el horario del estilista para ese día.
                    </span>
                </div>
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="appointment-service">Servicios</label>
                <div class="appointment-picker">
                    <SelectField id="appointment-service"
                                 v-model="selectedServiceId"
                                 placeholder="Elegí un servicio"
                                 :options="serviceOptions" />
                    <button type="button" class="pill-btn pill-btn--ghost" @click="addService">Agregar</button>
                </div>
            </div>

            <ul v-if="pickedServices.length" class="appointment-lines">
                <li v-for="line in pickedServices" :key="line.serviceId" class="appointment-line">
                    <div class="appointment-line__info">
                        <p class="appointment-line__name">{{ line.name }}</p>
                        <p class="appointment-line__meta">{{ line.durationMinutes }} min · {{ currency.format(line.price) }}</p>
                    </div>

                    <div class="appointment-line__qty">
                        <button type="button"
                                class="catalog-icon-btn"
                                :aria-label="`Quitar una unidad de ${line.name}`"
                                @click="changeQuantity(line, -1)">
                            <span class="material-symbols-rounded" aria-hidden="true">remove</span>
                        </button>
                        <span>{{ line.quantity }}</span>
                        <button type="button"
                                class="catalog-icon-btn"
                                :aria-label="`Agregar una unidad de ${line.name}`"
                                @click="changeQuantity(line, 1)">
                            <span class="material-symbols-rounded" aria-hidden="true">add</span>
                        </button>
                    </div>

                    <button type="button"
                            class="catalog-icon-btn catalog-icon-btn--danger"
                            :aria-label="`Quitar ${line.name}`"
                            @click="removeService(line.serviceId)">
                        <span class="material-symbols-rounded" aria-hidden="true">close</span>
                    </button>
                </li>
            </ul>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="appointment-notes">Notas</label>
                <textarea id="appointment-notes"
                          v-model="form.notes"
                          class="field-input"
                          rows="2"
                          maxlength="300"
                          placeholder="Detalles del turno (opcional)"></textarea>
            </div>

            <div v-if="pickedServices.length" class="appointment-totals">
                <p class="appointment-summary">{{ totalMinutes }} min · termina {{ endTime }}</p>

                <dl class="appointment-totals__list">
                    <div class="appointment-totals__row appointment-totals__row--grand">
                        <dt>Total</dt>
                        <dd>{{ currency.format(grandTotal) }}</dd>
                    </div>
                    <div class="appointment-totals__row">
                        <dt>ISV</dt>
                        <dd>{{ currency.format(taxTotal) }}</dd>
                    </div>
                    <div class="appointment-totals__row">
                        <dt>Subtotal</dt>
                        <dd>{{ currency.format(baseTotal) }}</dd>
                    </div>
                </dl>
            </div>

            <div class="catalog-form__actions">
                <button type="button" class="pill-btn pill-btn--ghost" :disabled="isSaving" @click="emit('close')">
                    Cancelar
                </button>
                <button type="submit" class="pill-btn pill-btn--primary" :disabled="isSaving">
                    {{ isSaving ? "Guardando..." : "Agendar cita" }}
                </button>
            </div>
        </form>
    </ModalShell>
</template>

<script setup>
import { computed, onMounted, ref, watch } from "vue";
import { formatTime12h } from "../../data/time";
import {
    createSchedule,
    deleteSchedule,
    getSchedules,
    getStylists,
    updateSchedule
} from "../../services/catalogService";
import ConfirmDialog from "../ui/ConfirmDialog.vue";
import FilterMenu from "../ui/FilterMenu.vue";
import ModalShell from "../ui/ModalShell.vue";
import SelectField from "../ui/SelectField.vue";
import TimeField from "../ui/TimeField.vue";
import SuccessDialog from "../ui/SuccessDialog.vue";

const props = defineProps({
    canManage: {
        type: Boolean,
        default: false
    },
    stylistId: {
        type: Number,
        default: null
    }
});

const DAYS = ["Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo"];

const SORT_OPTIONS = [
    { value: "name-asc", label: "Estilista (A - Z)" },
    { value: "name-desc", label: "Estilista (Z - A)" }
];

const items = ref([]);
const stylists = ref([]);
const stylistFilter = ref([]);
const sortKey = ref("name-asc");
const listVersion = ref(0);
const isLoading = ref(true);
const loadError = ref("");
const actionError = ref("");
const formError = ref("");
const isSaving = ref(false);
const showForm = ref(false);
const editingId = ref(null);
const deleteTarget = ref(null);
const showSuccess = ref(false);
const successTitle = ref("Guardado correctamente");
const successMessage = ref("");
const form = ref(emptyForm());

const formTitle = computed(() => (editingId.value ? "Editar horario" : "Nuevo horario"));

const activeStylists = computed(() => stylists.value.filter((stylist) => stylist.isActive));

const stylistSelectOptions = computed(() =>
    activeStylists.value.map((stylist) => ({ value: String(stylist.id), label: stylist.fullName }))
);

const dayOptions = DAYS.map((day) => ({ value: day, label: day }));
const stylistOptions = computed(() => stylists.value.map((stylist) => ({ value: String(stylist.id), label: stylist.fullName })).sort((first, second) => first.label.localeCompare(second.label)));

const groups = computed(() => {
    const byStylist = new Map();

    stylists.value.forEach((stylist) => {
        byStylist.set(stylist.id, {
            id: stylist.id,
            fullName: stylist.fullName,
            specialty: stylist.specialty,
            rows: []
        });
    });

    items.value.forEach((row) => {
        if (!byStylist.has(row.stylistId)) {
            byStylist.set(row.stylistId, {
                id: row.stylistId,
                fullName: row.stylistName,
                specialty: "",
                rows: []
            });
        }

        byStylist.get(row.stylistId).rows.push(row);
    });

    const list = [...byStylist.values()];
    const visible = props.stylistId ? list.filter((group) => group.id === props.stylistId) : list.filter((group) => group.rows.length);

    const filtered = stylistFilter.value.length
        ? visible.filter((group) => stylistFilter.value.includes(String(group.id)))
        : visible;

    return filtered
        .map((group) => ({
            ...group,
            rows: [...group.rows].sort(
                (first, second) => DAYS.indexOf(first.dayOfWeek) - DAYS.indexOf(second.dayOfWeek)
            )
        }))
        .sort((first, second) =>
            sortKey.value === "name-desc"
                ? second.fullName.localeCompare(first.fullName)
                : first.fullName.localeCompare(second.fullName)
        );
});

function emptyForm() {
    return {
        stylistId: props.stylistId ? String(props.stylistId) : "",
        dayOfWeek: "Lunes",
        startTime: "09:00",
        endTime: "17:00"
    };
}

function toApiTime(value) {
    return value.length === 5 ? `${value}:00` : value;
}

async function load() {
    isLoading.value = true;
    loadError.value = "";

    try {
        items.value = await getSchedules(props.stylistId ?? undefined);
        listVersion.value += 1;
    } catch (error) {
        items.value = [];
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

async function loadStylists() {
    try { stylists.value = await getStylists(); } catch { stylists.value = []; }
}

function openCreate(stylistId = null) {
    editingId.value = null;
    form.value = emptyForm();
    form.value.stylistId = stylistId ? String(stylistId) : "";
    formError.value = "";
    showForm.value = true;
}

function openEdit(item) {
    editingId.value = item.id;
    form.value = { stylistId: String(item.stylistId), dayOfWeek: item.dayOfWeek, startTime: (item.startTime || "").slice(0, 5), endTime: (item.endTime || "").slice(0, 5) };
    formError.value = "";
    showForm.value = true;
}

function validateForm() {
    if (!form.value.stylistId) {
        return "Elegí un estilista para el horario.";
    }

    if (!form.value.startTime || !form.value.endTime) {
        return "Indicá la hora de inicio y la hora de fin.";
    }

    if (form.value.endTime <= form.value.startTime) {
        return "La hora de fin debe ser mayor que la hora de inicio.";
    }

    const [startHour, startMinute] = form.value.startTime.split(":").map(Number);
    const [endHour, endMinute] = form.value.endTime.split(":").map(Number);
    const durationMinutes = endHour * 60 + endMinute - (startHour * 60 + startMinute);
    if (durationMinutes < 30) {
        return "El horario debe tener al menos 30 minutos de duración.";
    }
    return "";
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
        const payload = {
            stylistId: Number(form.value.stylistId),
            dayOfWeek: form.value.dayOfWeek,
            startTime: toApiTime(form.value.startTime),
            endTime: toApiTime(form.value.endTime)
        };

        const wasEditing = Boolean(editingId.value);

        if (editingId.value) {
            await updateSchedule(editingId.value, payload);
        } else {
            await createSchedule(payload);
        }

        showForm.value = false;
        await load();
        await loadStylists();
        successTitle.value = wasEditing ? "Horario actualizado" : "Horario creado";
        successMessage.value = wasEditing
            ? "Se guardaron los cambios del horario."
            : "Se creó el horario correctamente.";
        showSuccess.value = true;
    } catch (error) {
        formError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}

async function confirmDelete() {
    const target = deleteTarget.value;

    if (!target) {
        return;
    }

    isSaving.value = true;
    actionError.value = "";

    try {
        await deleteSchedule(target.id);
        deleteTarget.value = null;
        await load();
    } catch (error) {
        deleteTarget.value = null;
        actionError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}

watch([stylistFilter, sortKey], () => {
    listVersion.value += 1;
});

onMounted(() => {
    load();
    loadStylists();
});
</script>

<template>
    <section class="catalog-panel">
        <div class="catalog-toolbar">
            <h3>{{ props.stylistId ? "Mis horarios" : "Horarios del equipo" }}</h3>

            <div class="catalog-toolbar__actions">
                <FilterMenu v-if="!props.stylistId && items.length"
                            label="Filtros"
                            all-label="Todos los estilistas"
                            :options="stylistOptions"
                            :model-value="stylistFilter"
                            :sort-options="SORT_OPTIONS"
                            :sort-value="sortKey"
                            @update:model-value="stylistFilter = $event"
                            @update:sort-value="sortKey = $event" />

                <button v-if="props.canManage"
                        type="button"
                        class="pill-btn pill-btn--primary"
                        @click="openCreate()">
                    <span class="material-symbols-rounded" aria-hidden="true">add</span>
                    Nuevo horario
                </button>
            </div>
        </div>

        <p v-if="actionError" class="catalog-alert" role="alert">{{ actionError }}</p>

        <p v-if="isLoading" class="catalog-state">Cargando horarios...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="load">Reintentar</button>
        </div>

        <p v-else-if="!items.length" class="catalog-state">Todavía no hay horarios registrados.</p>

        <p v-else-if="!groups.length" class="catalog-state">
            No hay horarios para los estilistas seleccionados.
        </p>

        <div v-else class="schedule-list">
            <article v-for="(group, index) in groups"
                     :key="`${group.id}-${listVersion}`"
                     class="schedule-card catalog-appear"
                     :style="{ animationDelay: `${index * 45}ms` }">
                <header class="schedule-card__head">
                    <div>
                        <p class="schedule-card__name">{{ group.fullName }}</p>
                        <p v-if="group.specialty" class="schedule-card__specialty">{{ group.specialty }}</p>
                    </div>

                    <div class="schedule-card__actions">
                        <span class="catalog-chip">
                            {{ group.rows.length }} {{ group.rows.length === 1 ? "día" : "días" }}
                        </span>
                        <button v-if="props.canManage" type="button" class="catalog-icon-btn"
                                title="Agregar horario"
                                :aria-label="`Agregar horario a ${group.fullName}`"
                                @click="openCreate(group.id)">
                            <span class="material-symbols-rounded" aria-hidden="true">add</span>
                        </button>
                    </div>
                </header>

                <ul class="schedule-days">
                    <li v-for="row in group.rows" :key="row.id" class="schedule-day">
                        <span class="schedule-day__name">{{ row.dayOfWeek }}</span>
                        <span class="schedule-day__hours">
                            {{ formatTime12h(row.startTime) }} a {{ formatTime12h(row.endTime) }}
                        </span>

                        <div v-if="props.canManage" class="schedule-day__actions">
                            <button type="button" class="catalog-icon-btn" title="Editar"
                                    :aria-label="`Editar horario del ${row.dayOfWeek}`"
                                    @click="openEdit(row)">
                                <span class="material-symbols-rounded" aria-hidden="true">edit</span>
                            </button>
                            <button type="button" class="catalog-icon-btn catalog-icon-btn--danger" title="Eliminar"
                                    :aria-label="`Eliminar horario del ${row.dayOfWeek}`"
                                    @click="deleteTarget = row">
                                <span class="material-symbols-rounded" aria-hidden="true">delete</span>
                            </button>
                        </div>
                    </li>

                    <li v-if="!group.rows.length" class="schedule-day schedule-day--empty">
                        Sin horarios registrados.
                    </li>
                </ul>
            </article>
        </div>

        <ModalShell v-if="showForm" :title="formTitle" @close="showForm = false">
            <form class="catalog-form" @submit.prevent="submit">
                <p v-if="formError" class="catalog-form__error" role="alert">{{ formError }}</p>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="schedule-stylist">Estilista</label>
                    <SelectField id="schedule-stylist"
                                 v-model="form.stylistId"
                                 placeholder="Elegí un estilista"
                                 :options="stylistSelectOptions"
                                 :disabled="Boolean(props.stylistId)" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="schedule-day">Día</label>
                    <SelectField id="schedule-day" v-model="form.dayOfWeek" :options="dayOptions" />
                </div>

                <div class="catalog-form__row">
                    <div class="catalog-form__field">
                        <label class="catalog-form__label" for="schedule-start">Hora de inicio</label>
                        <TimeField id="schedule-start" v-model="form.startTime" />
                    </div>

                    <div class="catalog-form__field">
                        <label class="catalog-form__label" for="schedule-end">Hora de fin</label>
                        <TimeField id="schedule-end" v-model="form.endTime" />
                    </div>
                </div>

                <span class="catalog-form__hint">
                    La hora de fin debe ser mayor que la de inicio. El sistema también revisa choques con otros horarios.
                </span>

                <div class="catalog-form__actions">
                    <button type="button" class="pill-btn pill-btn--ghost" :disabled="isSaving" @click="showForm = false">
                        Cancelar
                    </button>
                    <button type="submit" class="pill-btn pill-btn--primary" :disabled="isSaving">
                        {{ isSaving ? "Guardando..." : "Guardar" }}
                    </button>
                </div>
            </form>
        </ModalShell>

        <ConfirmDialog v-if="deleteTarget"
                       title="Eliminar horario"
                       :message="`¿Seguro que querés eliminar el horario del ${deleteTarget.dayOfWeek} de ${deleteTarget.stylistName}?`"
                       :busy="isSaving"
                       @confirm="confirmDelete"
                       @cancel="deleteTarget = null" />

        <SuccessDialog v-if="showSuccess"
                       :title="successTitle"
                       :message="successMessage"
                       @close="showSuccess = false" />
    </section>
</template>

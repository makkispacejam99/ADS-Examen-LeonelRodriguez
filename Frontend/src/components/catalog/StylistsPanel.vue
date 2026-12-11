<script setup>
import { computed, onMounted, onUnmounted, ref, watch } from "vue";
import {
    createStylist,
    deleteStylist,
    getStylists,
    updateStylist
} from "../../services/catalogService";
import ConfirmDialog from "../ui/ConfirmDialog.vue";
import FilterMenu from "../ui/FilterMenu.vue";
import ModalShell from "../ui/ModalShell.vue";
import SuccessDialog from "../ui/SuccessDialog.vue";

const props = defineProps({
    canManage: {
        type: Boolean,
        default: false
    }
});

const STATUS_OPTIONS = [
    { value: "active", label: "Activos" },
    { value: "inactive", label: "Inactivos" }
];

const SORT_OPTIONS = [
    { value: "name-asc", label: "Nombre (A - Z)" },
    { value: "name-desc", label: "Nombre (Z - A)" }
];

const items = ref([]);
const search = ref("");
const statusFilter = ref([]);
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

let searchTimerId = null;

const formTitle = computed(() => (editingId.value ? "Editar estilista" : "Nuevo estilista"));

const visibleItems = computed(() => {
    const filtered = statusFilter.value.length
        ? items.value.filter((item) => statusFilter.value.includes(item.isActive ? "active" : "inactive"))
        : items.value;

    const list = [...filtered];

    return list.sort((first, second) =>
        sortKey.value === "name-desc"
            ? second.fullName.localeCompare(first.fullName)
            : first.fullName.localeCompare(second.fullName)
    );
});

function emptyForm() {
    return { fullName: "", specialty: "", isActive: true };
}

async function load() {
    isLoading.value = true;
    loadError.value = "";

    try {
        items.value = await getStylists(search.value.trim());
        listVersion.value += 1;
    } catch (error) {
        items.value = [];
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

function openCreate() {
    editingId.value = null;
    form.value = emptyForm();
    formError.value = "";
    showForm.value = true;
}

function openEdit(item) {
    editingId.value = item.id;
    form.value = {
        fullName: item.fullName,
        specialty: item.specialty,
        isActive: item.isActive
    };
    formError.value = "";
    showForm.value = true;
}

function validateForm() {
    const fullName = form.value.fullName.trim();
    const specialty = form.value.specialty.trim();

    if (fullName.length < 3 || fullName.length > 100) {
        return "El nombre debe tener entre 3 y 100 caracteres.";
    }

    if (specialty.length < 3 || specialty.length > 100) {
        return "La especialidad debe tener entre 3 y 100 caracteres.";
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
            fullName: form.value.fullName.trim(),
            specialty: form.value.specialty.trim(),
            isActive: form.value.isActive
        };

        const wasEditing = Boolean(editingId.value);
        const name = payload.fullName;

        if (editingId.value) {
            await updateStylist(editingId.value, payload);
        } else {
            await createStylist(payload);
        }

        showForm.value = false;
        await load();
        successTitle.value = wasEditing ? "Estilista actualizado" : "Estilista creado";
        successMessage.value = wasEditing ? `Se guardaron los cambios de ${name}.` : `Se creó el estilista ${name}.`;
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
        await deleteStylist(target.id);
        deleteTarget.value = null;
        await load();
    } catch (error) {
        deleteTarget.value = null;
        actionError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}

watch(search, () => {
    window.clearTimeout(searchTimerId);
    searchTimerId = window.setTimeout(load, 250);
});

watch([statusFilter, sortKey], () => {
    listVersion.value += 1;
});

onMounted(load);

onUnmounted(() => {
    window.clearTimeout(searchTimerId);
});
</script>

<template>
    <section class="catalog-panel">
        <div class="catalog-toolbar">
            <label class="catalog-search">
                <span class="material-symbols-rounded" aria-hidden="true">search</span>
                <input v-model="search"
                       type="text"
                       placeholder="Buscar estilista..."
                       aria-label="Buscar estilista" />
            </label>

            <div class="catalog-toolbar__actions">
                <FilterMenu v-if="items.length"
                            label="Filtros"
                            all-label="Todos los estados"
                            :options="STATUS_OPTIONS"
                            :model-value="statusFilter"
                            :sort-options="SORT_OPTIONS"
                            :sort-value="sortKey"
                            @update:model-value="statusFilter = $event"
                            @update:sort-value="sortKey = $event" />

                <button v-if="props.canManage"
                        type="button"
                        class="pill-btn pill-btn--primary"
                        @click="openCreate">
                    <span class="material-symbols-rounded" aria-hidden="true">add</span>
                    Nuevo estilista
                </button>
            </div>
        </div>

        <p v-if="actionError" class="catalog-alert" role="alert">{{ actionError }}</p>

        <p v-if="isLoading" class="catalog-state">Cargando estilistas...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="load">Reintentar</button>
        </div>

        <p v-else-if="!items.length" class="catalog-state">
            {{ search.trim() ? "No encontramos estilistas con ese texto." : "Todavía no hay estilistas registrados." }}
        </p>

        <p v-else-if="!visibleItems.length" class="catalog-state">
            No hay estilistas con el estado seleccionado.
        </p>

        <div v-else class="catalog-list">
            <article v-for="(item, index) in visibleItems"
                     :key="`${item.id}-${listVersion}`"
                     class="catalog-card catalog-appear"
                     :style="{ animationDelay: `${index * 40}ms` }">
                <header class="catalog-card__head">
                    <h3 class="catalog-card__title">{{ item.fullName }}</h3>
                    <span class="catalog-chip" :class="item.isActive ? 'catalog-chip--ok' : 'catalog-chip--off'">
                        {{ item.isActive ? "Activo" : "Inactivo" }}
                    </span>
                </header>

                <p class="catalog-card__text">{{ item.specialty }}</p>

                <div class="catalog-card__foot">
                    <span class="catalog-chip">Estilista</span>

                    <div v-if="props.canManage" class="catalog-card__actions">
                        <button type="button"
                                class="catalog-icon-btn"
                                :aria-label="`Editar ${item.fullName}`"
                                title="Editar"
                                @click="openEdit(item)">
                            <span class="material-symbols-rounded" aria-hidden="true">edit</span>
                        </button>
                        <button type="button"
                                class="catalog-icon-btn catalog-icon-btn--danger"
                                :aria-label="`Eliminar ${item.fullName}`"
                                title="Eliminar"
                                @click="deleteTarget = item">
                            <span class="material-symbols-rounded" aria-hidden="true">delete</span>
                        </button>
                    </div>
                </div>
            </article>
        </div>

        <ModalShell v-if="showForm" :title="formTitle" @close="showForm = false">
            <form class="catalog-form" @submit.prevent="submit">
                <p v-if="formError" class="catalog-form__error" role="alert">{{ formError }}</p>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="stylist-name">Nombre completo</label>
                    <input id="stylist-name" v-model="form.fullName" class="field-input" type="text" maxlength="100" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="stylist-specialty">Especialidad</label>
                    <input id="stylist-specialty"
                           v-model="form.specialty"
                           class="field-input"
                           type="text"
                           maxlength="100"
                           placeholder="Color, cortes, uñas..." />
                </div>

                <label v-if="editingId" class="catalog-check">
                    <input v-model="form.isActive" type="checkbox" />
                    Estilista activo
                </label>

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
                       title="Eliminar estilista"
                       :message="`¿Seguro que querés eliminar a '${deleteTarget.fullName}'? Si tiene citas u horarios, el sistema pedirá desactivarlo en su lugar.`"
                       :busy="isSaving"
                       @confirm="confirmDelete"
                       @cancel="deleteTarget = null" />

        <SuccessDialog v-if="showSuccess"
                       :title="successTitle"
                       :message="successMessage"
                       @close="showSuccess = false" />
    </section>
</template>

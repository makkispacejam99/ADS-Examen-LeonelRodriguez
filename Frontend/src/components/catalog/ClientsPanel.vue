<script setup>
import { computed, onMounted, onUnmounted, ref, watch } from "vue";
import { deleteClient, getClients } from "../../services/clientService";
import ClientForm from "./ClientForm.vue";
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
const isSaving = ref(false);
const showForm = ref(false);
const editingItem = ref(null);
const deleteTarget = ref(null);
const showSuccess = ref(false);
const successTitle = ref("Guardado correctamente");
const successMessage = ref("");

let searchTimerId = null;

const formTitle = computed(() => (editingItem.value ? "Editar cliente" : "Nuevo cliente"));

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

async function load() {
    isLoading.value = true;
    loadError.value = "";

    try {
        items.value = await getClients(search.value.trim());
        listVersion.value += 1;
    } catch (error) {
        items.value = [];
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

function openCreate() {
    editingItem.value = null;
    showForm.value = true;
}

function openEdit(item) {
    editingItem.value = item;
    showForm.value = true;
}

async function handleSaved(client) {
    const wasEditing = Boolean(editingItem.value);
    const name = client?.fullName || editingItem.value?.fullName || "";
    showForm.value = false;
    editingItem.value = null;
    await load();
    successTitle.value = wasEditing ? "Cliente actualizado" : "Cliente creado";
    successMessage.value = name
        ? (wasEditing ? `Se guardaron los cambios de ${name}.` : `Se creó el cliente ${name}.`)
        : "El cliente se guardó correctamente.";
    showSuccess.value = true;
}

async function confirmDelete() {
    const target = deleteTarget.value;

    if (!target) {
        return;
    }

    isSaving.value = true;
    actionError.value = "";

    try {
        await deleteClient(target.id);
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
                       placeholder="Buscar cliente..."
                       aria-label="Buscar cliente" />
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
                    <span class="material-symbols-rounded" aria-hidden="true">person_add</span>
                    Nuevo cliente
                </button>
            </div>
        </div>

        <p v-if="actionError" class="catalog-alert" role="alert">{{ actionError }}</p>

        <p v-if="isLoading" class="catalog-state">Cargando clientes...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="load">Reintentar</button>
        </div>

        <p v-else-if="!items.length" class="catalog-state">
            {{ search.trim() ? "No encontramos clientes con ese texto." : "Todavía no hay clientes registrados." }}
        </p>

        <p v-else-if="!visibleItems.length" class="catalog-state">
            No hay clientes con el estado seleccionado.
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

                <p class="catalog-card__text">{{ item.phone }}</p>
                <p class="catalog-card__text">{{ item.email }}</p>

                <div class="catalog-card__foot">
                    <span class="catalog-chip">Cliente</span>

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

        <ModalShell v-if="showForm"
                    :title="formTitle"
                    @close="showForm = false; editingItem = null">
            <ClientForm :client="editingItem" @saved="handleSaved" @cancel="showForm = false; editingItem = null" />
        </ModalShell>

        <ConfirmDialog v-if="deleteTarget"
                       title="Eliminar cliente"
                       :message="`¿Seguro que querés eliminar a '${deleteTarget.fullName}'? Esta acción no se puede deshacer.`"
                       :busy="isSaving"
                       @confirm="confirmDelete"
                       @cancel="deleteTarget = null" />

        <SuccessDialog v-if="showSuccess"
                       :title="successTitle"
                       :message="successMessage"
                       @close="showSuccess = false" />
    </section>
</template>

<script setup>
import { computed, onMounted, onUnmounted, ref, watch } from "vue";
import {
    createClient,
    deleteClient,
    getClients,
    updateClient
} from "../../services/clientService";
import ConfirmDialog from "../ui/ConfirmDialog.vue";
import FilterMenu from "../ui/FilterMenu.vue";
import ModalShell from "../ui/ModalShell.vue";

const props = defineProps({
    canManage: {
        type: Boolean,
        default: false
    }
});

const PHONE_PATTERN = /^\+504\s?\d{4}-?\d{4}$/;
const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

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
const form = ref(emptyForm());

let searchTimerId = null;

const formTitle = computed(() => (editingId.value ? "Editar cliente" : "Nuevo cliente"));

// Clientes visibles: filtra por estado y aplica el orden elegido.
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
    return { fullName: "", phone: "", email: "", isActive: true };
}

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
    editingId.value = null;
    form.value = emptyForm();
    formError.value = "";
    showForm.value = true;
}

function openEdit(item) {
    editingId.value = item.id;
    form.value = {
        fullName: item.fullName,
        phone: item.phone,
        email: item.email,
        isActive: item.isActive
    };
    formError.value = "";
    showForm.value = true;
}

function validateForm() {
    const fullName = form.value.fullName.trim();
    const phone = form.value.phone.trim();
    const email = form.value.email.trim();

    if (fullName.length < 2 || fullName.length > 120) {
        return "El nombre debe tener entre 2 y 120 caracteres.";
    }

    if (!PHONE_PATTERN.test(phone)) {
        return "El teléfono debe tener formato hondureño: +504 9999-9999.";
    }

    if (!EMAIL_PATTERN.test(email) || email.length > 120) {
        return "El correo electrónico no tiene un formato válido.";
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
            phone: form.value.phone.trim(),
            email: form.value.email.trim(),
            isActive: form.value.isActive
        };

        if (editingId.value) {
            await updateClient(editingId.value, payload);
        } else {
            await createClient(payload);
        }

        showForm.value = false;
        await load();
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

        <ModalShell v-if="showForm" :title="formTitle" @close="showForm = false">
            <form class="catalog-form" @submit.prevent="submit">
                <p v-if="formError" class="catalog-form__error" role="alert">{{ formError }}</p>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="client-name">Nombre completo</label>
                    <input id="client-name" v-model="form.fullName" class="field-input" type="text" maxlength="120" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="client-phone">Teléfono</label>
                    <input id="client-phone"
                           v-model="form.phone"
                           class="field-input"
                           type="tel"
                           maxlength="25"
                           placeholder="+504 9999-9999" />
                    <span class="catalog-form__hint">Formato hondureño: +504 9999-9999.</span>
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="client-email">Correo electrónico</label>
                    <input id="client-email"
                           v-model="form.email"
                           class="field-input"
                           type="email"
                           maxlength="120"
                           placeholder="cliente@correo.com" />
                </div>

                <label v-if="editingId" class="catalog-check">
                    <input v-model="form.isActive" type="checkbox" />
                    Cliente activo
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
                       title="Eliminar cliente"
                       :message="`¿Seguro que querés eliminar a '${deleteTarget.fullName}'? Esta acción no se puede deshacer.`"
                       :busy="isSaving"
                       @confirm="confirmDelete"
                       @cancel="deleteTarget = null" />
    </section>
</template>

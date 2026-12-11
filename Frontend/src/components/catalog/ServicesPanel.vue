<script setup>
import { computed, onMounted, onUnmounted, ref, watch } from "vue";
import { deleteService, getCategories, getServices } from "../../services/catalogService";
import ConfirmDialog from "../ui/ConfirmDialog.vue";
import FilterMenu from "../ui/FilterMenu.vue";
import ServiceForm from "./ServiceForm.vue";
import SuccessDialog from "../ui/SuccessDialog.vue";

const props = defineProps({
    canManage: {
        type: Boolean,
        default: false
    },
    initialSearch: {
        type: String,
        default: ""
    }
});

const UNCATEGORIZED = "Sin categoría";

const SORT_OPTIONS = [
    { value: "name-asc", label: "Nombre (A - Z)" },
    { value: "name-desc", label: "Nombre (Z - A)" },
    { value: "price-asc", label: "Precio (menor a mayor)" },
    { value: "price-desc", label: "Precio (mayor a menor)" }
];

const currency = new Intl.NumberFormat("es-HN", {
    style: "currency",
    currency: "HNL",
    minimumFractionDigits: 2
});

const items = ref([]);
const categories = ref([]);
const search = ref(props.initialSearch);
const activeCategories = ref([]);
const sortKey = ref("name-asc");
const currentPage = ref(1);
const PAGE_SIZE = 4;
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

const categoryOptions = computed(() => {
    const names = new Set(items.value.map((item) => item.categoryName || UNCATEGORIZED));

    return [...names]
        .sort((first, second) => first.localeCompare(second))
        .map((name) => ({ value: name, label: name }));
});

const visibleItems = computed(() => {
    const filtered = activeCategories.value.length
        ? items.value.filter((item) => activeCategories.value.includes(item.categoryName || UNCATEGORIZED))
        : items.value;

    const list = [...filtered];

    if (sortKey.value === "price-asc") {
        list.sort((first, second) => first.price - second.price);
    } else if (sortKey.value === "price-desc") {
        list.sort((first, second) => second.price - first.price);
    } else if (sortKey.value === "name-desc") {
        list.sort((first, second) => second.name.localeCompare(first.name));
    } else {
        list.sort((first, second) => first.name.localeCompare(second.name));
    }

    return list;
});

const pageCount = computed(() => Math.max(1, Math.ceil(visibleItems.value.length / PAGE_SIZE)));

const safePage = computed(() => Math.min(currentPage.value, pageCount.value));

const pagedItems = computed(() =>
    visibleItems.value.slice((safePage.value - 1) * PAGE_SIZE, safePage.value * PAGE_SIZE)
);

const pageNumbers = computed(() => {
    const total = pageCount.value;
    const start = Math.max(1, Math.min(safePage.value - 2, total - 4));
    const end = Math.min(total, start + 4);

    return Array.from({ length: end - start + 1 }, (_, index) => start + index);
});

const rangeLabel = computed(() => {
    const from = (safePage.value - 1) * PAGE_SIZE + 1;
    const to = Math.min(safePage.value * PAGE_SIZE, visibleItems.value.length);

    return `${from} - ${to} de ${visibleItems.value.length}`;
});

function goToPage(page) {
    currentPage.value = Math.min(Math.max(1, page), pageCount.value);
}

async function load() {
    isLoading.value = true;
    loadError.value = "";

    try {
        items.value = await getServices({ search: search.value.trim() });
        listVersion.value += 1;
    } catch (error) {
        items.value = [];
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

async function loadCategories() {
    try {
        categories.value = await getCategories();
    } catch {
        categories.value = [];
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

async function handleSaved() {
    const wasEditing = Boolean(editingItem.value);
    const name = editingItem.value?.name || "";
    showForm.value = false;
    editingItem.value = null;
    await load();
    successTitle.value = wasEditing ? "Servicio actualizado" : "Servicio creado";
    successMessage.value = name
        ? (wasEditing ? `Se guardaron los cambios de ${name}.` : `Se creó el servicio ${name}.`)
        : "El servicio se guardó correctamente.";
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
        await deleteService(target.id);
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
    currentPage.value = 1;
    window.clearTimeout(searchTimerId);
    searchTimerId = window.setTimeout(load, 250);
});

watch([activeCategories, sortKey], () => {
    currentPage.value = 1;
    listVersion.value += 1;
});

watch(currentPage, () => {
    listVersion.value += 1;
});

onMounted(() => {
    load();
    loadCategories();
});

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
                       placeholder="Buscar servicio..."
                       aria-label="Buscar servicio" />
            </label>

            <div class="catalog-toolbar__actions">
                <FilterMenu v-if="items.length"
                            label="Filtros"
                            all-label="Todas las categorías"
                            :options="categoryOptions"
                            :model-value="activeCategories"
                            :sort-options="SORT_OPTIONS"
                            :sort-value="sortKey"
                            @update:model-value="activeCategories = $event"
                            @update:sort-value="sortKey = $event" />

                <button v-if="props.canManage"
                        type="button"
                        class="pill-btn pill-btn--primary"
                        @click="openCreate">
                    <span class="material-symbols-rounded" aria-hidden="true">add</span>
                    Nuevo servicio
                </button>
            </div>
        </div>

        <p v-if="actionError" class="catalog-alert" role="alert">{{ actionError }}</p>

        <p v-if="isLoading" class="catalog-state">Cargando servicios...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="load">Reintentar</button>
        </div>

        <p v-else-if="!items.length" class="catalog-state">
            {{ search.trim() ? "No encontramos servicios con ese texto." : "Todavía no hay servicios registrados." }}
        </p>

        <p v-else-if="!visibleItems.length" class="catalog-state">
            No hay servicios con las categorías seleccionadas.
        </p>

        <div v-else>
            <div class="service-table">
                <div class="service-row service-row--head" aria-hidden="true">
                    <span>Detalle</span>
                    <span class="is-right">Base</span>
                    <span class="is-right">ISV 15 %</span>
                    <span class="is-right">Total</span>
                    <span></span>
                    <span></span>
                </div>

                <div v-for="(item, index) in pagedItems"
                     :key="`${item.id}-${listVersion}`"
                     class="service-row catalog-appear"
                     :style="{ animationDelay: `${index * 45}ms` }">
                    <div class="service-row__info">
                        <span class="service-row__category">{{ item.categoryName || UNCATEGORIZED }}</span>
                        <p class="service-row__name">{{ item.name }}</p>
                        <p class="service-row__meta">
                            {{ item.description }} · {{ item.durationMinutes }} min
                        </p>
                    </div>

                    <span class="service-row__price">
                        <span class="service-row__label">Base</span>{{ currency.format(item.price) }}
                    </span>
                    <span class="service-row__price">
                        <span class="service-row__label">ISV</span>{{ currency.format(item.taxAmount) }}
                    </span>
                    <span class="service-row__price service-row__price--total">
                        <span class="service-row__label">Total</span>{{ currency.format(item.totalWithTax) }}
                    </span>

                    <span v-if="!item.isActive" class="catalog-chip catalog-chip--off">Inactivo</span>
                    <span v-else></span>

                    <div v-if="props.canManage" class="service-row__actions">
                        <button type="button"
                                class="catalog-icon-btn"
                                :aria-label="`Editar ${item.name}`"
                                title="Editar"
                                @click="openEdit(item)">
                            <span class="material-symbols-rounded" aria-hidden="true">edit</span>
                        </button>
                        <button type="button"
                                class="catalog-icon-btn catalog-icon-btn--danger"
                                :aria-label="`Eliminar ${item.name}`"
                                title="Eliminar"
                                @click="deleteTarget = item">
                            <span class="material-symbols-rounded" aria-hidden="true">delete</span>
                        </button>
                    </div>
                </div>
            </div>

            <div class="service-pagination">
                <span class="service-pagination__range">{{ rangeLabel }}</span>

                <div class="service-pagination__controls">
                    <button type="button"
                            class="catalog-icon-btn"
                            aria-label="Página anterior"
                            title="Página anterior"
                            :disabled="safePage === 1"
                            @click="goToPage(safePage - 1)">
                        <span class="material-symbols-rounded" aria-hidden="true">chevron_left</span>
                    </button>

                    <button v-for="page in pageNumbers"
                            :key="page"
                            type="button"
                            class="service-pagination__page"
                            :class="{ 'service-pagination__page--active': page === safePage }"
                            :aria-current="page === safePage ? 'page' : undefined"
                            @click="goToPage(page)">
                        {{ page }}
                    </button>

                    <button type="button"
                            class="catalog-icon-btn"
                            aria-label="Página siguiente"
                            title="Página siguiente"
                            :disabled="safePage === pageCount"
                            @click="goToPage(safePage + 1)">
                        <span class="material-symbols-rounded" aria-hidden="true">chevron_right</span>
                    </button>
                </div>
            </div>
        </div>

        <ServiceForm v-if="showForm"
                     :service="editingItem"
                     :categories="categories"
                     @close="showForm = false"
                     @saved="handleSaved" />

        <ConfirmDialog v-if="deleteTarget"
                       title="Eliminar servicio"
                       :message="`¿Seguro que querés eliminar '${deleteTarget.name}'? Esta acción no se puede deshacer.`"
                       :busy="isSaving"
                       @confirm="confirmDelete"
                       @cancel="deleteTarget = null" />

        <SuccessDialog v-if="showSuccess"
                       :title="successTitle"
                       :message="successMessage"
                       @close="showSuccess = false" />
    </section>
</template>

<script setup>
import { computed, onMounted, ref, watch } from "vue";
import { adjustStock, getProducts, getSuppliers } from "../../services/inventoryService";
import { currencyFormatter } from "../../services/reportService";
import FilterMenu from "../ui/FilterMenu.vue";
import ModalShell from "../ui/ModalShell.vue";
import SelectField from "../ui/SelectField.vue";
import ProductForm from "./ProductForm.vue";
import SuccessDialog from "../ui/SuccessDialog.vue";

const props = defineProps({
    refreshKey: { type: Number, default: 0 }
});

const emit = defineEmits(["restock"]);

const STATUS_OPTIONS = [
    { value: "low", label: "Stock bajo" },
    { value: "normal", label: "Normal" }
];

const SORT_OPTIONS = [
    { value: "name-asc", label: "Nombre (A - Z)" },
    { value: "name-desc", label: "Nombre (Z - A)" },
    { value: "stock-asc", label: "Stock (menor a mayor)" },
    { value: "stock-desc", label: "Stock (mayor a menor)" }
];

const items = ref([]);
const suppliers = ref([]);
const search = ref("");
const supplierFilter = ref("");
const statusFilter = ref([]);
const sortKey = ref("name-asc");
const currentPage = ref(1);
const PAGE_SIZE = 5;
const listVersion = ref(0);
const isLoading = ref(true);
const loadError = ref("");
const actionError = ref("");
const isSaving = ref(false);
const showForm = ref(false);
const editingItem = ref(null);
const adjustTarget = ref(null);
const showSuccess = ref(false);
const successTitle = ref("Guardado correctamente");
const successMessage = ref("");
const adjustForm = ref({ deltaQuantity: "", notes: "" });
const adjustError = ref("");

const supplierOptions = computed(() => [
    { value: "", label: "Todos los proveedores" },
    ...suppliers.value.map((supplier) => ({ value: String(supplier.id), label: supplier.name }))
]);

const activeSuppliers = computed(() =>
    suppliers.value.filter((supplier) => supplier.isActive !== false)
);

const visibleItems = computed(() => {
    const term = search.value.trim().toLowerCase();

    let filtered = items.value;

    if (term) {
        filtered = filtered.filter((item) => item.name.toLowerCase().includes(term));
    }

    if (supplierFilter.value) {
        filtered = filtered.filter((item) => String(item.supplierId) === supplierFilter.value);
    }

    if (statusFilter.value.length) {
        filtered = filtered.filter((item) =>
            statusFilter.value.includes(item.isLowStock ? "low" : "normal")
        );
    }

    const list = [...filtered];

    if (sortKey.value === "stock-asc") {
        list.sort((first, second) => first.currentStock - second.currentStock);
    } else if (sortKey.value === "stock-desc") {
        list.sort((first, second) => second.currentStock - first.currentStock);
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

function stockLabel(item) {
    return `${item.currentStock} / mín. ${item.minimumStock}`;
}

async function load() {
    isLoading.value = true;
    loadError.value = "";

    try {
        const [productList, supplierList] = await Promise.all([getProducts(), getSuppliers()]);
        items.value = productList;
        suppliers.value = supplierList;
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

async function handleSaved() {
    const wasEditing = Boolean(editingItem.value);
    const name = editingItem.value?.name || "";
    showForm.value = false;
    editingItem.value = null;
    await load();
    successTitle.value = wasEditing ? "Producto actualizado" : "Producto creado";
    successMessage.value = name
        ? (wasEditing ? `Se guardaron los cambios de ${name}.` : `Se creó el producto ${name}.`)
        : "El producto se guardó correctamente.";
    showSuccess.value = true;
}

function openAdjust(item) {
    adjustTarget.value = item;
    adjustForm.value = { deltaQuantity: "", notes: "" };
    adjustError.value = "";
}

async function submitAdjust() {
    const delta = Number(adjustForm.value.deltaQuantity);

    if (!Number.isInteger(delta) || delta === 0) {
        adjustError.value = "Indicá una cantidad distinta de cero. Positivo suma, negativo resta.";
        return;
    }

    isSaving.value = true;
    adjustError.value = "";

    try {
        await adjustStock(adjustTarget.value.id, {
            deltaQuantity: delta,
            notes: adjustForm.value.notes.trim() || null
        });
        const adjustedName = adjustTarget.value?.name || "";
        adjustTarget.value = null;
        await load();
        successTitle.value = "Stock ajustado";
        successMessage.value = adjustedName
            ? `Se actualizó el stock de ${adjustedName}.`
            : "Se actualizó el stock correctamente.";
        showSuccess.value = true;
    } catch (error) {
        adjustError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}

watch(search, () => {
    currentPage.value = 1;
});

watch([supplierFilter, statusFilter, sortKey], () => {
    currentPage.value = 1;
    listVersion.value += 1;
});

watch(() => props.refreshKey, (value, oldValue) => {
    if (value !== oldValue) load();
});

onMounted(load);
</script>

<template>
    <section class="catalog-panel">
        <div class="catalog-toolbar inventory-toolbar">
            <label class="catalog-search">
                <span class="material-symbols-rounded" aria-hidden="true">search</span>
                <input v-model="search"
                       type="text"
                       placeholder="Buscar producto..."
                       aria-label="Buscar producto" />
            </label>

            <div class="catalog-toolbar__actions">
                <div class="inventory-supplier-filter">
                    <SelectField id="inventory-supplier"
                                 v-model="supplierFilter"
                                 placeholder="Todos los proveedores"
                                 :options="supplierOptions" />
                </div>

                <FilterMenu v-if="items.length"
                            label="Filtros"
                            all-label="Todos los estados"
                            :options="STATUS_OPTIONS"
                            :model-value="statusFilter"
                            :sort-options="SORT_OPTIONS"
                            :sort-value="sortKey"
                            @update:model-value="statusFilter = $event"
                            @update:sort-value="sortKey = $event" />

                <button type="button" class="pill-btn pill-btn--primary" @click="openCreate">
                    <span class="material-symbols-rounded" aria-hidden="true">add</span>
                    Nuevo producto
                </button>
            </div>
        </div>

        <p v-if="actionError" class="catalog-alert" role="alert">{{ actionError }}</p>

        <p v-if="isLoading" class="catalog-state">Cargando productos...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="load">Reintentar</button>
        </div>

        <p v-else-if="!items.length" class="catalog-state">
            {{ search.trim() ? "No encontramos productos con ese texto." : "Todavía no hay productos registrados." }}
        </p>

        <p v-else-if="!visibleItems.length" class="catalog-state">
            No hay productos con los filtros seleccionados.
        </p>

        <div v-else>
            <div class="inventory-table-wrap">
                <table class="inventory-table">
                    <thead>
                        <tr>
                            <th>Producto</th>
                            <th>Proveedor</th>
                            <th class="is-right">Stock</th>
                            <th class="is-right">Costo</th>
                            <th class="is-right">Venta</th>
                            <th>Estado</th>
                            <th class="is-actions">Acciones</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="(item, index) in pagedItems"
                            :key="`${item.id}-${listVersion}`"
                            class="catalog-appear"
                            :style="{ animationDelay: `${index * 45}ms` }">
                            <td>
                                <span class="inventory-category">{{ item.category }}</span>
                                <p class="inventory-name">{{ item.name }}</p>
                                <p class="inventory-meta">{{ item.supplierName || "Sin proveedor" }}</p>
                            </td>
                            <td>{{ item.supplierName || "-" }}</td>
                            <td class="is-right inventory-stock" :class="{ 'inventory-stock--low': item.isLowStock }">
                                {{ stockLabel(item) }}
                            </td>
                            <td class="is-right">{{ currencyFormatter.format(item.unitCost) }}</td>
                            <td class="is-right">{{ currencyFormatter.format(item.salePrice) }}</td>
                            <td>
                                <span v-if="item.isLowStock" class="catalog-chip catalog-chip--alert inventory-chip--low">Stock bajo</span>
                                <span v-else-if="!item.isActive" class="catalog-chip catalog-chip--off">Inactivo</span>
                                <span v-else class="catalog-chip catalog-chip--ok">Normal</span>
                            </td>
                            <td class="is-actions">
                                <div class="inventory-actions">
                                    <button type="button"
                                            class="catalog-icon-btn"
                                            :aria-label="`Solicitar reposición de ${item.name}`"
                                            title="Solicitar reposición"
                                            @click="emit('restock', item)">
                                        <span class="material-symbols-rounded" aria-hidden="true">assignment_return</span>
                                    </button>
                                    <button type="button"
                                            class="catalog-icon-btn"
                                            :aria-label="`Ajustar stock de ${item.name}`"
                                            title="Ajustar stock"
                                            @click="openAdjust(item)">
                                        <span class="material-symbols-rounded" aria-hidden="true">tune</span>
                                    </button>
                                    <button type="button"
                                            class="catalog-icon-btn"
                                            :aria-label="`Editar ${item.name}`"
                                            title="Editar"
                                            @click="openEdit(item)">
                                        <span class="material-symbols-rounded" aria-hidden="true">edit</span>
                                    </button>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>

            <div v-if="visibleItems.length > PAGE_SIZE" class="service-pagination">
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

        <ProductForm v-if="showForm"
                     :product="editingItem"
                     :suppliers="editingItem ? suppliers : activeSuppliers"
                     @close="showForm = false; editingItem = null"
                     @saved="handleSaved" />

        <ModalShell v-if="adjustTarget"
                    title="Ajustar stock"
                    :subtitle="adjustTarget.name"
                    @close="adjustTarget = null">
            <form class="catalog-form" @submit.prevent="submitAdjust">
                <p v-if="adjustError" class="catalog-form__error" role="alert">{{ adjustError }}</p>

                <p class="catalog-form__hint">
                    Stock actual: {{ adjustTarget.currentStock }} · Mínimo: {{ adjustTarget.minimumStock }}
                </p>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="adjust-delta">Cantidad (+ suma, − resta)</label>
                    <input id="adjust-delta"
                           v-model="adjustForm.deltaQuantity"
                           class="field-input"
                           type="number"
                           step="1" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="adjust-notes">Nota (opcional)</label>
                    <input id="adjust-notes" v-model="adjustForm.notes" class="field-input" type="text" maxlength="250" />
                </div>

                <div class="catalog-form__actions">
                    <button type="button" class="pill-btn pill-btn--ghost" :disabled="isSaving" @click="adjustTarget = null">
                        Cancelar
                    </button>
                    <button type="submit" class="pill-btn pill-btn--primary" :disabled="isSaving">
                        {{ isSaving ? "Guardando..." : "Aplicar ajuste" }}
                    </button>
                </div>
            </form>
        </ModalShell>

        <SuccessDialog v-if="showSuccess"
                       :title="successTitle"
                       :message="successMessage"
                       @close="showSuccess = false" />
    </section>
</template>


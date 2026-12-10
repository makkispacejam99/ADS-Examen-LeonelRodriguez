<script setup>
import { computed, onMounted, ref, watch } from "vue";
import { createRestock, getProducts, getRestocks, getSuppliers, receiveRestock } from "../../services/inventoryService";
import { formatDateTimeLabel } from "../../services/reportService";
import { getRestockDocumentName } from "../../services/restockName";
import ConfirmDialog from "../ui/ConfirmDialog.vue";
import FilterMenu from "../ui/FilterMenu.vue";
import ModalShell from "../ui/ModalShell.vue";
import RestockCreatedDialog from "./RestockCreatedDialog.vue";
import SelectField from "../ui/SelectField.vue";

const props = defineProps({
    refreshKey: { type: Number, default: 0 },
    presetProduct: {
        type: Object,
        default: null
    }
});

const emit = defineEmits(["changed", "create-requested"]);

const STATUS_OPTIONS = [
    { value: "Pendiente", label: "Pendientes" },
    { value: "Recibida", label: "Recibidas" }
];

const items = ref([]);
const products = ref([]);
const suppliers = ref([]);
const statusFilter = ref([]);
const currentPage = ref(1);
const PAGE_SIZE = 5;
const listVersion = ref(0);
const isLoading = ref(true);
const loadError = ref("");
const actionError = ref("");
const isSaving = ref(false);
const showForm = ref(false);
const formError = ref("");
const receiveTarget = ref(null);
const createdRestock = ref(null);
const pdfFiles = ref({});
const form = ref(createForm());

const productOptions = computed(() => products.value.map((product) => ({ value: String(product.id), label: product.name })));

const supplierOptions = computed(() =>
    suppliers.value
        .filter((supplier) => supplier.isActive !== false)
        .map((supplier) => ({ value: String(supplier.id), label: supplier.name }))
);

const visibleItems = computed(() => statusFilter.value.length ? items.value.filter((item) => statusFilter.value.includes(item.status)) : items.value);

const pageCount = computed(() => Math.max(1, Math.ceil(visibleItems.value.length / PAGE_SIZE)));
const safePage = computed(() => Math.min(currentPage.value, pageCount.value));
const pagedItems = computed(() => visibleItems.value.slice((safePage.value - 1) * PAGE_SIZE, safePage.value * PAGE_SIZE));
const pageNumbers = computed(() => { const total = pageCount.value; const start = Math.max(1, Math.min(safePage.value - 2, total - 4)); const end = Math.min(total, start + 4); return Array.from({ length: end - start + 1 }, (_, index) => start + index); });
const rangeLabel = computed(() => {
    const from = (safePage.value - 1) * PAGE_SIZE + 1;
    const to = Math.min(safePage.value * PAGE_SIZE, visibleItems.value.length);
    return `${from} - ${to} de ${visibleItems.value.length}`;
});

function goToPage(page) { currentPage.value = Math.min(Math.max(1, page), pageCount.value); }

function createForm(preset = null) {
    return {
        productId: preset ? String(preset.id) : "",
        supplierId: preset ? String(preset.supplierId) : "",
        quantity: "",
        notes: preset && preset.isLowStock ? "Stock bajo" : ""
    };
}

function getSupplier(item) { return suppliers.value.find((supplier) => String(supplier.id) === String(item.supplierId)) || null; }

function withSupplierData(item) {
    const supplier = getSupplier(item);
    return { ...item, supplierContact: supplier?.contactName || "", supplierPhone: supplier?.phone || "", supplierEmail: supplier?.email || "", pdfFileName: getRestockDocumentName(item) };
}

async function rememberPdf(restock) {
    const data = withSupplierData(restock);
    const { buildRestockPdf } = await import("../../services/restockPdf");
    pdfFiles.value = { ...pdfFiles.value, [data.id]: { restock: data, url: URL.createObjectURL(buildRestockPdf(data)) } };
    return data;
}

async function openPdf(item) {
    createdRestock.value = pdfFiles.value[item.id]?.restock || await rememberPdf(item);
}

function closeCreated() { createdRestock.value = null; }

function syncSupplierFromProduct() {
    const product = products.value.find((item) => String(item.id) === form.value.productId);
    if (product) form.value.supplierId = String(product.supplierId);
}

async function load() {
    isLoading.value = true;
    loadError.value = "";

    try {
        const [restockList, productList, supplierList] = await Promise.all([
            getRestocks(),
            getProducts(),
            getSuppliers()
        ]);
        items.value = restockList;
        products.value = productList;
        suppliers.value = supplierList;
        listVersion.value += 1;
    } catch (error) {
        items.value = [];
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

function openCreate(preset = null) {
    form.value = createForm(preset);
    formError.value = "";
    showForm.value = true;
}

function validateForm() {
    const quantity = Number(form.value.quantity);

    if (!form.value.productId) {
        return "Elegí un producto para solicitar la reposición.";
    }

    if (!form.value.supplierId) {
        return "Elegí un proveedor para la solicitud.";
    }

    if (!Number.isInteger(quantity) || quantity <= 0) {
        return "La cantidad a reabastecer debe ser mayor que cero.";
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
        const created = await createRestock({
            productId: Number(form.value.productId),
            supplierId: Number(form.value.supplierId),
            quantity: Number(form.value.quantity),
            notes: form.value.notes.trim()
        });
        const data = await rememberPdf(created);
        showForm.value = false;
        createdRestock.value = data;
        await load();
        emit("changed");
    } catch (error) {
        formError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}

async function confirmReceive() {
    const target = receiveTarget.value;

    if (!target) {
        return;
    }

    isSaving.value = true;
    actionError.value = "";

    try {
        await receiveRestock(target.id);
        receiveTarget.value = null;
        await load();
        emit("changed");
    } catch (error) {
        receiveTarget.value = null;
        actionError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}

watch(statusFilter, () => {
    currentPage.value = 1;
    listVersion.value += 1;
});

watch(() => form.value.productId, () => syncSupplierFromProduct());

watch(() => props.refreshKey, (value, oldValue) => {
    if (value !== oldValue) load();
});

watch(() => props.presetProduct, (preset) => {
    if (preset) {
        openCreate(preset);
        emit("create-requested");
    }
});

onMounted(load);
</script>

<template>
    <section class="catalog-panel">
        <div class="catalog-toolbar">
            <div class="inventory-summary">
                <span class="catalog-chip">{{ items.length }} solicitud(es)</span>
                <span class="catalog-chip catalog-chip--ok">
                    {{ items.filter((item) => item.status === 'Pendiente').length }} pendiente(s)
                </span>
            </div>

            <div class="catalog-toolbar__actions">
                <FilterMenu v-if="items.length"
                            label="Filtros"
                            all-label="Todos los estados"
                            :options="STATUS_OPTIONS"
                            :model-value="statusFilter"
                            @update:model-value="statusFilter = $event" />

                <button type="button" class="pill-btn pill-btn--primary" @click="openCreate()">
                    <span class="material-symbols-rounded" aria-hidden="true">add</span>
                    Nueva solicitud
                </button>
            </div>
        </div>

        <p v-if="actionError" class="catalog-alert" role="alert">{{ actionError }}</p>

        <p v-if="isLoading" class="catalog-state">Cargando reposiciones...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="load">Reintentar</button>
        </div>

        <p v-else-if="!items.length" class="catalog-state">Todavía no hay solicitudes de reposición.</p>

        <p v-else-if="!visibleItems.length" class="catalog-state">No hay solicitudes con el estado seleccionado.</p>

        <div v-else>
            <div class="inventory-table-wrap">
                <table class="inventory-table">
                    <thead>
                        <tr>
                            <th>Producto</th>
                            <th>Proveedor</th>
                            <th class="is-right">Cantidad</th>
                            <th>Pedido</th>
                            <th>Estado</th>
                            <th class="is-actions">Acción</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="(item, index) in pagedItems"
                            :key="`${item.id}-${listVersion}`"
                            class="catalog-appear"
                            :style="{ animationDelay: `${index * 45}ms` }">
                            <td>
                                <p class="inventory-name">{{ item.productName }}</p>
                                <p v-if="item.notes" class="inventory-meta">{{ item.notes }}</p>
                            </td>
                            <td>{{ item.supplierName || "-" }}</td>
                            <td class="is-right inventory-stock">{{ item.quantity }}</td>
                            <td>
                                {{ formatDateTimeLabel(item.requestedAt) }}
                                <p v-if="item.receivedAt" class="inventory-meta">
                                    Recibida: {{ formatDateTimeLabel(item.receivedAt) }}
                                </p>
                            </td>
                            <td>
                                <span class="catalog-chip"
                                      :class="item.status === 'Pendiente' ? 'catalog-chip--off' : 'catalog-chip--ok'">
                                    {{ item.status }}
                                </span>
                            </td>
                            <td class="is-actions">
                                <div v-if="item.status === 'Pendiente'" class="inventory-action-cell">
                                    <button type="button" class="catalog-icon-btn" :aria-label="`Ver solicitud ${getRestockDocumentName(item)}`" :title="`Ver solicitud ${getRestockDocumentName(item)}`" @click="openPdf(item)">
                                        <span class="material-symbols-rounded" aria-hidden="true">visibility</span>
                                    </button>
                                    <button type="button" class="pill-btn pill-btn--primary inventory-receive" aria-label="Recibir" title="Recibir" :disabled="isSaving" @click="receiveTarget = item">
                                        <span class="material-symbols-rounded" aria-hidden="true">inventory_2</span><span class="inventory-receive__label">Recibir</span>
                                    </button>
                                </div>
                                <span v-else class="inventory-meta">Stock: {{ item.updatedProductStock }}</span>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>

            <div v-if="visibleItems.length > PAGE_SIZE" class="service-pagination">
                <span class="service-pagination__range">{{ rangeLabel }}</span>

                <div class="service-pagination__controls">
                    <button type="button" class="catalog-icon-btn" aria-label="Página anterior" title="Página anterior" :disabled="safePage === 1" @click="goToPage(safePage - 1)"><span class="material-symbols-rounded" aria-hidden="true">chevron_left</span></button>
                    <button v-for="page in pageNumbers" :key="page" type="button" class="service-pagination__page" :class="{ 'service-pagination__page--active': page === safePage }" :aria-current="page === safePage ? 'page' : undefined" @click="goToPage(page)">{{ page }}</button>
                    <button type="button" class="catalog-icon-btn" aria-label="Página siguiente" title="Página siguiente" :disabled="safePage === pageCount" @click="goToPage(safePage + 1)"><span class="material-symbols-rounded" aria-hidden="true">chevron_right</span></button>
                </div>
            </div>
        </div>

        <ModalShell v-if="showForm" title="Solicitar reposición" @close="showForm = false">
            <form class="catalog-form" @submit.prevent="submit">
                <p v-if="formError" class="catalog-form__error" role="alert">{{ formError }}</p>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="restock-product-panel">Producto</label>
                    <SelectField id="restock-product-panel"
                                 v-model="form.productId"
                                 placeholder="Elegí un producto"
                                 :options="productOptions" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="restock-supplier-panel">Proveedor</label>
                    <SelectField id="restock-supplier-panel"
                                 v-model="form.supplierId"
                                 placeholder="Elegí un proveedor"
                                 :options="supplierOptions" />
                    <span class="catalog-form__hint">Por defecto se usa el proveedor del producto.</span>
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="restock-quantity-panel">Cantidad a pedir</label>
                    <input id="restock-quantity-panel"
                           v-model="form.quantity"
                           class="field-input"
                           type="number"
                           min="1"
                           step="1" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="restock-notes-panel">Nota (opcional)</label>
                    <input id="restock-notes-panel" v-model="form.notes" class="field-input" type="text" maxlength="250" />
                </div>

                <div class="catalog-form__actions">
                    <button type="button" class="pill-btn pill-btn--ghost" :disabled="isSaving" @click="showForm = false">
                        Cancelar
                    </button>
                    <button type="submit" class="pill-btn pill-btn--primary" :disabled="isSaving">
                        {{ isSaving ? "Guardando..." : "Solicitar" }}
                    </button>
                </div>
            </form>
        </ModalShell>

        <RestockCreatedDialog v-if="createdRestock"
                              :restock="createdRestock"
                              :pdf-url="pdfFiles[createdRestock.id]?.url || ''"
                              @close="closeCreated" />

        <ConfirmDialog v-if="receiveTarget"
                       title="Recibir reposición"
                       :message="`¿Confirmás que llegaron ${receiveTarget.quantity} unidad(es) de '${receiveTarget.productName}'? El stock se actualizará.`"
                       confirm-label="Recibir"
                       :busy="isSaving"
                       @confirm="confirmReceive"
                       @cancel="receiveTarget = null" />
    </section>
</template>


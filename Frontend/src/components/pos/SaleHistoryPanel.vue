<script setup>
import { computed, onMounted, ref, watch } from "vue";
import { getStylists } from "../../services/catalogService";
import DateField from "../ui/DateField.vue";
import SelectField from "../ui/SelectField.vue";
import SaleReceipt from "./SaleReceipt.vue";
import { getSale, getSalesHistory } from "../../services/billingService";
import {
    currencyFormatter,
    currentMonthRange,
    formatDateTimeLabel
} from "../../services/reportService";

const props = defineProps({
    refreshKey: { type: Number, default: 0 }
});

const PAYMENT_OPTIONS = [
    { value: "", label: "Todos" },
    { value: "Efectivo", label: "Efectivo" },
    { value: "Tarjeta", label: "Tarjeta" },
    { value: "Transferencia", label: "Transferencia" }
];

const STATUS_OPTIONS = [
    { value: "", label: "Todos" },
    { value: "Emitida", label: "Emitidas" },
    { value: "Anulada", label: "Anuladas" }
];

const TYPE_OPTIONS = [
    { value: "", label: "Todos" },
    { value: "Cita", label: "Desde cita" },
    { value: "Directa", label: "Venta directa" }
];

const range = currentMonthRange();
const fromDate = ref(range.fromDate);
const toDate = ref(range.toDate);
const status = ref("");
const paymentMethod = ref("");
const type = ref("");
const stylistId = ref("");
const search = ref("");

const stylists = ref([]);
const sales = ref([]);
const currentPage = ref(1);
const PAGE_SIZE = 5;
const isLoading = ref(false);
const loadError = ref("");
const actionError = ref("");
const selectedSale = ref(null);
const isLoadingSale = ref(false);

const stylistOptions = computed(() => [
    { value: "", label: "Todos" },
    ...stylists.value
        .filter((s) => s.isActive !== false)
        .map((s) => ({ value: String(s.id), label: s.fullName }))
]);

const issuedTotal = computed(() =>
    sales.value
        .filter((s) => s.status === "Emitida")
        .reduce((sum, s) => sum + (s.totalAmount || 0), 0)
);

const pageCount = computed(() => Math.max(1, Math.ceil(sales.value.length / PAGE_SIZE)));

const safePage = computed(() => Math.min(currentPage.value, pageCount.value));

const pagedSales = computed(() =>
    sales.value.slice((safePage.value - 1) * PAGE_SIZE, safePage.value * PAGE_SIZE)
);

const pageNumbers = computed(() => {
    const total = pageCount.value;
    const start = Math.max(1, Math.min(safePage.value - 2, total - 4));
    const end = Math.min(total, start + 4);

    return Array.from({ length: end - start + 1 }, (_, index) => start + index);
});

const rangeLabel = computed(() => {
    const from = (safePage.value - 1) * PAGE_SIZE + 1;
    const to = Math.min(safePage.value * PAGE_SIZE, sales.value.length);

    return `${from} - ${to} de ${sales.value.length}`;
});

function goToPage(page) {
    currentPage.value = Math.min(Math.max(1, page), pageCount.value);
}

function numberLabel(id) {
    return `FAC-${String(id).padStart(6, "0")}`;
}

async function loadSales() {
    currentPage.value = 1;

    if (!fromDate.value || !toDate.value) {
        actionError.value = "Indicá una fecha desde y una fecha hasta.";
        return;
    }
    if (toDate.value < fromDate.value) {
        actionError.value = "La fecha hasta no puede ser anterior a la fecha desde.";
        return;
    }

    actionError.value = "";
    isLoading.value = true;
    loadError.value = "";

    try {
        sales.value = await getSalesHistory({
            status: status.value || undefined,
            paymentMethod: paymentMethod.value || undefined,
            type: type.value || undefined,
            fromDate: fromDate.value,
            toDate: toDate.value,
            search: search.value.trim() || undefined,
            stylistId: stylistId.value ? Number(stylistId.value) : undefined
        });
    } catch (error) {
        sales.value = [];
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

async function loadStylistList() {
    try {
        stylists.value = await getStylists();
    } catch {
        stylists.value = [];
    }
}

function clearFilters() {
    const r = currentMonthRange();
    fromDate.value = r.fromDate;
    toDate.value = r.toDate;
    status.value = "";
    paymentMethod.value = "";
    type.value = "";
    stylistId.value = "";
    search.value = "";
    loadSales();
}

async function viewSale(row) {
    isLoadingSale.value = row.id;
    actionError.value = "";

    try {
        selectedSale.value = await getSale(row.id);
    } catch (error) {
        actionError.value = error.message;
    } finally {
        isLoadingSale.value = false;
    }
}

onMounted(() => {
    loadStylistList();
    loadSales();
});

watch(() => props.refreshKey, (value, oldValue) => {
    if (value !== oldValue) loadSales();
});
</script>

<template>
    <section class="catalog-panel billing-panel">
        <p v-if="actionError" class="catalog-alert" role="alert">{{ actionError }}</p>

        <div class="billing-filters">
            <div class="catalog-form__field">
                <label class="catalog-form__label" for="billing-from">Desde</label>
                <DateField id="billing-from" v-model="fromDate" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="billing-to">Hasta</label>
                <DateField id="billing-to" v-model="toDate" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="billing-status">Estado</label>
                <SelectField id="billing-status" v-model="status" :options="STATUS_OPTIONS" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="billing-method">Método de pago</label>
                <SelectField id="billing-method" v-model="paymentMethod" :options="PAYMENT_OPTIONS" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="billing-type">Origen</label>
                <SelectField id="billing-type" v-model="type" :options="TYPE_OPTIONS" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="billing-stylist">Estilista</label>
                <SelectField id="billing-stylist" v-model="stylistId" :options="stylistOptions" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="billing-search">Cliente o factura</label>
                <input id="billing-search"
                       v-model="search"
                       type="search"
                       class="field-input"
                       placeholder="Nombre, # o FAC-…"
                       @keyup.enter="loadSales" />
            </div>

            <div class="billing-filter-actions">
                <button type="button" class="pill-btn pill-btn--primary" :disabled="isLoading" @click="loadSales">
                    <span class="material-symbols-rounded" aria-hidden="true">search</span>
                    {{ isLoading ? "Consultando..." : "Consultar" }}
                </button>
                <button type="button" class="pill-btn pill-btn--ghost" :disabled="isLoading" @click="clearFilters">Limpiar</button>
            </div>
        </div>

        <p v-if="isLoading" class="catalog-state">Consultando facturas...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="loadSales">Reintentar</button>
        </div>

        <template v-else>
            <div class="billing-summary">
                <span class="catalog-chip">{{ sales.length }} factura(s)</span>
                <span class="catalog-chip">{{ currencyFormatter.format(issuedTotal) }} en emitidas</span>
            </div>

            <article class="surface-card billing-card">
                <div class="billing-table-wrap">
                    <table class="billing-table">
                        <thead>
                            <tr>
                                <th>Factura</th>
                                <th>Fecha</th>
                                <th>Cliente</th>
                                <th>Cobrado por</th>
                                <th>Método</th>
                                <th class="is-right">Total</th>
                                <th>Estado</th>
                                <th class="is-actions">Comprobante</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-for="row in pagedSales" :key="row.id">
                                <td class="billing-number">{{ numberLabel(row.id) }}</td>
                                <td>{{ formatDateTimeLabel(row.createdAt) }}</td>
                                <td>{{ row.clientName || "-" }}</td>
                                <td>{{ row.createdByName || "-" }}</td>
                                <td>{{ row.paymentMethod }}</td>
                                <td class="is-right">{{ currencyFormatter.format(row.totalAmount) }}</td>
                                <td>
                                    <span class="catalog-chip" :class="row.status === 'Anulada' ? 'catalog-chip--off' : 'catalog-chip--ok'">{{ row.status }}</span>
                                </td>
                                <td class="is-actions">
                                    <button type="button"
                                            class="catalog-icon-btn"
                                            :disabled="isLoadingSale === row.id"
                                            :aria-label="`Ver comprobante ${numberLabel(row.id)}`"
                                            @click="viewSale(row)">
                                        <span class="material-symbols-rounded" aria-hidden="true">receipt_long</span>
                                    </button>
                                </td>
                            </tr>
                            <tr v-if="!sales.length">
                                <td colspan="8" class="billing-empty">Sin facturas para estos filtros.</td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </article>

            <div v-if="sales.length > PAGE_SIZE" class="service-pagination">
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
        </template>

        <SaleReceipt v-if="selectedSale"
                     :sale="selectedSale"
                     :stylist-name="selectedSale.stylistName || ''"
                     @close="selectedSale = null"
                     @new-sale="selectedSale = null" />
    </section>
</template>

<style scoped>
    .billing-filters {
        display: grid;
        grid-template-columns: repeat(3, minmax(0, 1fr));
        gap: 0.6rem;
        align-items: end;
    }

    .billing-filter-actions {
        display: flex;
        gap: 0.5rem;
        flex-wrap: wrap;
    }

    .billing-summary {
        display: flex;
        gap: 0.5rem;
        flex-wrap: wrap;
    }

    .billing-card {
        padding: 1.25rem 1.4rem;
        min-width: 0;
        overflow: hidden;
    }

    .billing-table-wrap {
        overflow-x: auto;
        min-width: 0;
    }

    .billing-table {
        width: 100%;
        min-width: 900px;
        border-collapse: collapse;
        font-size: 0.9rem;
        line-height: 1.5;
        color: var(--text-primary);
    }

    .billing-table th {
        padding: 0.85rem 1.1rem;
        border-bottom: 1px solid var(--border-subtle);
        color: var(--text-secondary);
        font-size: 0.72rem;
        font-weight: 700;
        letter-spacing: 0.05em;
        text-transform: uppercase;
        text-align: left;
        white-space: nowrap;
    }

    .billing-table td {
        padding: 1rem 1.1rem;
        border-bottom: 1px solid var(--border-subtle);
        vertical-align: top;
    }

    .billing-table tbody tr:last-child td {
        border-bottom: none;
    }

    .billing-table .is-right {
        text-align: right;
    }

    .billing-table .is-actions {
        text-align: right;
    }

    .billing-empty {
        padding: 1.4rem 1.1rem;
        color: var(--text-secondary);
        text-align: center;
    }

    .billing-number {
        font-variant-numeric: tabular-nums;
        white-space: nowrap;
        font-weight: 700;
    }

    @media (max-width: 900px) {
        .billing-filters {
            grid-template-columns: repeat(2, minmax(0, 1fr));
        }
    }

    @media (max-width: 560px) {
        .billing-filters {
            grid-template-columns: minmax(0, 1fr);
        }
    }
</style>

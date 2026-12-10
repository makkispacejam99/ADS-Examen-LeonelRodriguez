<script setup>
import { computed, onMounted, ref } from "vue";
import { getStylists } from "../../services/catalogService";
import DateField from "../ui/DateField.vue";
import SelectField from "../ui/SelectField.vue";
import {
    currencyFormatter,
    currentMonthRange,
    formatDateTimeLabel,
    getCancelledAppointmentsAudit
} from "../../services/reportService";

const REASON_OPTIONS = [
    { value: "", label: "Todos los motivos" },
    { value: "Ausencia", label: "Ausencia" },
    { value: "Reprogramacion", label: "Reprogramación" },
    { value: "Inconformidad", label: "Inconformidad" },
    { value: "Falla operativa", label: "Falla operativa" },
    { value: "Otro", label: "Otro" }
];

const initialRange = currentMonthRange();
const fromDate = ref(initialRange.fromDate);
const toDate = ref(initialRange.toDate);
const stylistId = ref("");
const reason = ref("");
const search = ref("");
const stylists = ref([]);
const audit = ref(null);
const isLoading = ref(false);
const loadError = ref("");
const actionError = ref("");

const stylistOptions = computed(() => [
    { value: "", label: "Todos los estilistas" },
    ...stylists.value
        .filter((stylist) => stylist.isActive !== false)
        .map((stylist) => ({ value: String(stylist.id), label: stylist.fullName }))
]);

async function loadAudit() {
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
        audit.value = await getCancelledAppointmentsAudit({
            fromDate: fromDate.value,
            toDate: toDate.value,
            stylistId: stylistId.value ? Number(stylistId.value) : undefined,
            reason: reason.value || undefined,
            search: search.value.trim() || undefined
        });
    } catch (error) {
        audit.value = null;
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

async function loadStylists() {
    try {
        stylists.value = await getStylists();
    } catch {
        stylists.value = [];
    }
}

function clearFilters() {
    stylistId.value = "";
    reason.value = "";
    search.value = "";
    loadAudit();
}

function billedByLabel(row) {
    if (row.createdByName) {
        return row.createdByRole ? `${row.createdByName} (${row.createdByRole})` : row.createdByName;
    }
    return "-";
}

function cancelledByLabel(row) {
    if (row.cancelledByName) {
        return row.cancelledByRole ? `${row.cancelledByName} (${row.cancelledByRole})` : row.cancelledByName;
    }
    return "-";
}

onMounted(() => {
    loadStylists();
    loadAudit();
});
</script>

<template>
    <section class="catalog-panel">
        <div class="catalog-toolbar">
            <h3>Auditoría de cancelaciones</h3>
            <span v-if="audit" class="catalog-chip">{{ audit.totalCount }} cancelada(s)</span>
        </div>

        <p class="cancelled-hint">
            Registro de citas canceladas y facturas anuladas con su motivo y justificación. Solo Administrador y Gerente pueden ver esta información.
        </p>

        <div class="cancelled-filters">
            <div class="catalog-form__field">
                <label class="catalog-form__label" for="cancelled-from">Desde</label>
                <DateField id="cancelled-from" v-model="fromDate" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="cancelled-to">Hasta</label>
                <DateField id="cancelled-to" v-model="toDate" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="cancelled-stylist">Estilista</label>
                <SelectField id="cancelled-stylist" v-model="stylistId" :options="stylistOptions" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="cancelled-reason">Motivo</label>
                <SelectField id="cancelled-reason" v-model="reason" :options="REASON_OPTIONS" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="cancelled-search">Cliente</label>
                <input id="cancelled-search"
                       v-model="search"
                       type="search"
                       class="field-input"
                       placeholder="Buscar por nombre"
                       @keyup.enter="loadAudit" />
            </div>

            <div class="cancelled-filter-actions">
                <button type="button" class="pill-btn pill-btn--primary" :disabled="isLoading" @click="loadAudit">
                    <span class="material-symbols-rounded" aria-hidden="true">search</span>
                    {{ isLoading ? "Consultando..." : "Consultar" }}
                </button>
                <button type="button" class="pill-btn pill-btn--ghost" :disabled="isLoading" @click="clearFilters">
                    Limpiar
                </button>
            </div>
        </div>

        <p v-if="actionError" class="catalog-alert" role="alert">{{ actionError }}</p>

        <p v-if="isLoading" class="catalog-state">Consultando cancelaciones...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="loadAudit">Reintentar</button>
        </div>

        <template v-else-if="audit">
            <div class="cancelled-summary">
                <span class="catalog-chip">{{ audit.totalCount }} cita(s) cancelada(s)</span>
                <span class="catalog-chip">{{ currencyFormatter.format(audit.totalAmount) }} en citas canceladas</span>
                <span class="catalog-chip">{{ audit.voidedSalesCount }} factura(s) anulada(s)</span>
                <span class="catalog-chip">{{ currencyFormatter.format(audit.voidedSalesAmount) }} en facturas anuladas</span>
                <span v-if="audit.reason" class="catalog-chip catalog-chip--off">{{ audit.reason }}</span>
            </div>

            <article class="surface-card cancelled-card">
                <div class="cancelled-card__head">
                    <h4>Detalle de citas canceladas</h4>
                    <span class="catalog-chip">{{ audit.totalCount }} cancelada(s)</span>
                </div>
                <div class="cancelled-table-wrap">
                    <table class="cancelled-table">
                        <thead>
                            <tr>
                                <th>Fecha</th>
                                <th>Cliente</th>
                                <th>Estilista</th>
                                <th>Servicio cancelado</th>
                                <th>Cancelada por</th>
                                <th>Motivo</th>
                                <th>Justificación</th>
                                <th class="is-right">Total</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-for="row in audit.items" :key="row.id">
                                <td>{{ formatDateTimeLabel(row.appointmentDate) }}</td>
                                <td>{{ row.clientName }}</td>
                                <td>{{ row.stylistName }}</td>
                                <td>{{ row.services || "Sin detalle" }}</td>
                                <td>{{ cancelledByLabel(row) }}</td>
                                <td>{{ row.reason || "Sin motivo registrado" }}</td>
                                <td>{{ row.justification || "Sin justificación registrada" }}</td>
                                <td class="is-right">{{ currencyFormatter.format(row.totalAmount) }}</td>
                            </tr>
                            <tr v-if="!audit.items.length">
                                <td colspan="8" class="cancelled-empty">Sin citas canceladas para estos filtros.</td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </article>

            <article class="surface-card cancelled-card">
                <div class="cancelled-card__head">
                    <h4>Detalle de facturas anuladas</h4>
                    <span class="catalog-chip">{{ audit.voidedSalesCount }} anulada(s)</span>
                </div>
                <div class="cancelled-table-wrap">
                    <table class="cancelled-table">
                        <thead>
                            <tr>
                                <th>Fecha</th>
                                <th>Cliente</th>
                                <th>Estilista</th>
                                <th>Facturado por</th>
                                <th>Método</th>
                                <th class="is-right">Ítems</th>
                                <th class="is-right">Total anulado</th>
                                <th>Motivo</th>
                                <th>Justificación</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-for="row in audit.voidedSales" :key="row.id">
                                <td>{{ formatDateTimeLabel(row.createdAt) }}</td>
                                <td>{{ row.clientName }}</td>
                                <td>{{ row.stylistName || "Venta directa" }}</td>
                                <td>{{ billedByLabel(row) }}</td>
                                <td>{{ row.paymentMethod }}</td>
                                <td class="is-right">{{ row.itemsCount }}</td>
                                <td class="is-right">{{ currencyFormatter.format(row.totalAmount) }}</td>
                                <td>{{ row.reason || "Sin motivo registrado" }}</td>
                                <td>{{ row.justification || "Sin justificación registrada" }}</td>
                            </tr>
                            <tr v-if="!audit.voidedSales.length">
                                <td colspan="9" class="cancelled-empty">Sin facturas anuladas para estos filtros.</td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </article>
        </template>

        <p v-else class="catalog-state">Todavía no hay datos para mostrar.</p>
    </section>
</template>

<style scoped>
    .cancelled-hint {
        margin: 0;
        font-size: 0.82rem;
        color: var(--text-secondary);
    }

    .cancelled-filters {
        display: grid;
        grid-template-columns: repeat(3, minmax(0, 1fr));
        gap: 0.6rem;
        align-items: end;
    }

    .cancelled-filter-actions {
        display: flex;
        gap: 0.5rem;
        flex-wrap: wrap;
    }

    .cancelled-summary {
        display: flex;
        gap: 0.5rem;
        flex-wrap: wrap;
    }

    .cancelled-card {
        padding: 1.25rem 1.4rem;
        min-width: 0;
        overflow: hidden;
    }

    .cancelled-card__head {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 0.8rem;
        flex-wrap: wrap;
        margin-bottom: 1rem;
    }

    .cancelled-card__head h4 {
        margin: 0;
        font-family: var(--font-display);
        font-style: italic;
        font-size: 1rem;
        font-weight: 600;
        color: var(--text-primary);
    }

    .cancelled-table-wrap {
        overflow-x: auto;
        min-width: 0;
    }

    .cancelled-table {
        width: 100%;
        min-width: 900px;
        border-collapse: collapse;
        font-size: 0.9rem;
        line-height: 1.5;
        color: var(--text-primary);
    }

    .cancelled-table th {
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

    .cancelled-table td {
        padding: 1rem 1.1rem;
        border-bottom: 1px solid var(--border-subtle);
        vertical-align: top;
    }

    .cancelled-table tbody tr:last-child td {
        border-bottom: none;
    }

    .cancelled-table .is-right {
        text-align: right;
    }

    .cancelled-empty {
        padding: 1.4rem 1.1rem;
        color: var(--text-secondary);
        text-align: center;
    }

    @media (max-width: 900px) {
        .cancelled-filters {
            grid-template-columns: repeat(2, minmax(0, 1fr));
        }
    }

    @media (max-width: 560px) {
        .cancelled-filters {
            grid-template-columns: minmax(0, 1fr);
        }
    }
</style>

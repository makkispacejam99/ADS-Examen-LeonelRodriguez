<script setup>
import { computed, onMounted, ref } from "vue";
import { getStylists } from "../../services/catalogService";
import DateField from "../ui/DateField.vue";
import DashboardMetrics from "../dashboard/DashboardMetrics.vue";
import ReportCharts from "./ReportCharts.vue";
import SelectField from "../ui/SelectField.vue";
import {
    currencyFormatter,
    currentMonthRange,
    formatDateLabel,
    formatDateTimeLabel,
    getReportSummary
} from "../../services/reportService";
import {
    PAYMENT_OPTIONS,
    buildReportMetrics,
    cancelledPercentOf,
    completionPercentOf,
    periodLabelOf,
    personLabel
} from "../../utils/reportSummary";

const initialRange = currentMonthRange();
const fromDate = ref(initialRange.fromDate);
const toDate = ref(initialRange.toDate);
const paymentMethod = ref("");
const stylistId = ref("");
const stylists = ref([]);
const report = ref(null);
const isLoading = ref(false);
const isExporting = ref(false);
const loadError = ref("");
const actionError = ref("");

const stylistOptions = computed(() => [
    { value: "", label: "Todos los estilistas" },
    ...stylists.value
        .filter((stylist) => stylist.isActive !== false)
        .map((stylist) => ({ value: String(stylist.id), label: stylist.fullName }))
]);

const stylistName = computed(() =>
    stylistId.value
        ? stylists.value.find((stylist) => String(stylist.id) === stylistId.value)?.fullName || "Todos"
        : "Todos"
);

const completionPercent = computed(() => completionPercentOf(report.value));

const cancelledAppointmentsPercent = computed(() => cancelledPercentOf(report.value));

function billedByLabel(row) {
    return personLabel(row.createdByName, row.createdByRole);
}

function cancelledByLabel(row) {
    return personLabel(row.cancelledByName, row.cancelledByRole);
}

const periodLabel = computed(() => periodLabelOf(report.value));

const metrics = computed(() => buildReportMetrics(report.value));

const hasData = computed(() => Boolean(report.value));

async function downloadExcel() {
    if (!report.value || isExporting.value) {
        return;
    }

    isExporting.value = true;
    actionError.value = "";

    try {
        const { downloadReportExcel } = await import("../../services/reportExcel");
        await downloadReportExcel(report.value, periodLabel.value, stylistName.value);
    } catch {
        actionError.value = "No se pudo generar el archivo Excel. Intentá de nuevo.";
    } finally {
        isExporting.value = false;
    }
}

function printReport() {
    window.print();
}

async function loadReport() {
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
        report.value = await getReportSummary({
            fromDate: fromDate.value,
            toDate: toDate.value,
            paymentMethod: paymentMethod.value || undefined,
            stylistId: stylistId.value ? Number(stylistId.value) : undefined
        });
    } catch (error) {
        report.value = null;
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

onMounted(() => {
    loadStylists();
    loadReport();
});
</script>

<template>
    <section class="catalog-panel reports-print">
        <div class="catalog-toolbar">
            <h3>Reportes del salón</h3>

            <div class="catalog-toolbar__actions">
                <button type="button" class="pill-btn pill-btn--ghost" :disabled="!hasData" @click="printReport">
                    <span class="material-symbols-rounded" aria-hidden="true">print</span>
                    Imprimir / PDF
                </button>
                <button type="button" class="pill-btn pill-btn--primary" :disabled="!hasData || isExporting" @click="downloadExcel">
                    <span class="material-symbols-rounded" aria-hidden="true">download</span>
                    {{ isExporting ? "Generando Excel..." : "Descargar Excel" }}
                </button>
            </div>
        </div>

                    <p class="reports-hint">
            Métricas sobre ventas y citas ya registradas. Las ventas anuladas no suman en los métodos de pago.
        </p>

        <div class="reports-filters">
            <div class="catalog-form__field">
                <label class="catalog-form__label" for="report-from">Desde</label>
                <DateField id="report-from" v-model="fromDate" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="report-to">Hasta</label>
                <DateField id="report-to" v-model="toDate" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="report-payment">Método de pago</label>
                <SelectField id="report-payment" v-model="paymentMethod" :options="PAYMENT_OPTIONS" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="report-stylist">Estilista</label>
                <SelectField id="report-stylist" v-model="stylistId" :options="stylistOptions" />
            </div>

            <button type="button" class="pill-btn pill-btn--primary reports-filter-btn" :disabled="isLoading" @click="loadReport">
                <span class="material-symbols-rounded" aria-hidden="true">search</span>
                {{ isLoading ? "Consultando..." : "Consultar" }}
            </button>
        </div>

        <p v-if="actionError" class="catalog-alert" role="alert">{{ actionError }}</p>

        <p v-if="isLoading" class="catalog-state">Consultando el reporte...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="loadReport">Reintentar</button>
        </div>

        <template v-else-if="report">
            <p class="reports-period">Período: {{ periodLabel }}</p>

            <DashboardMetrics :metrics="metrics" />

            <ReportCharts
                :payment-methods="report.paymentMethods"
                :top-services="report.topServices"
                :least-services="report.leastServices"
                :appointments-total="report.appointmentsCount"
                :completed-appointments="report.completedAppointments"
                :cancelled-appointments="report.cancelledAppointments" />

            <div class="reports-two-columns">
                <article class="surface-card reports-card">
                    <h4>Servicios más pedidos</h4>
                    <div class="reports-table-wrap">
                        <table class="reports-table">
                            <thead>
                                <tr>
                                    <th>Servicio</th>
                                    <th class="is-right">Cantidad</th>
                                    <th class="is-right">Total</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr v-for="row in report.topServices" :key="row.serviceName">
                                    <td>{{ row.serviceName }}</td>
                                    <td class="is-right">{{ row.quantity }}</td>
                                    <td class="is-right">{{ currencyFormatter.format(row.totalAmount) }}</td>
                                </tr>
                                <tr v-if="!report.topServices.length">
                                    <td colspan="3" class="reports-empty reports-empty--cell">Sin servicios vendidos en el período.</td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </article>

                <article class="surface-card reports-card">
                    <h4>Ventas por método de pago</h4>
                    <div class="reports-table-wrap">
                        <table class="reports-table">
                            <thead>
                                <tr>
                                    <th>Método</th>
                                    <th class="is-right">Ventas</th>
                                    <th class="is-right">Total</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr v-for="row in report.paymentMethods" :key="row.paymentMethod">
                                    <td>{{ row.paymentMethod }}</td>
                                    <td class="is-right">{{ row.salesCount }}</td>
                                    <td class="is-right">{{ currencyFormatter.format(row.totalAmount) }}</td>
                                </tr>
                                <tr v-if="!report.paymentMethods.length">
                                    <td colspan="3" class="reports-empty reports-empty--cell">Sin ventas en el período.</td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </article>
            </div>

            <div class="reports-two-columns">
                <article class="surface-card reports-card">
                    <div class="reports-card__head">
                        <h4>Detalle de citas canceladas</h4>
                        <span class="catalog-chip">{{ report.cancelledAppointments }} cancelada(s)</span>
                    </div>
                    <div class="reports-table-wrap">
                        <table class="reports-table reports-table--compact">
                            <thead>
                                <tr>
                                    <th>Fecha</th>
                                    <th>Cliente</th>
                                    <th>Estilista</th>
                                    <th>Servicio cancelado</th>
                                    <th>Cancelada por</th>
                                    <th>Motivo</th>
                                    <th class="is-right">Total</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr v-for="row in report.cancelledAppointmentsList" :key="row.id">
                                    <td>{{ formatDateTimeLabel(row.appointmentDate) }}</td>
                                    <td>{{ row.clientName }}</td>
                                    <td>{{ row.stylistName }}</td>
                                    <td>{{ row.services || "Sin detalle" }}</td>
                                    <td>{{ cancelledByLabel(row) }}</td>
                                    <td>{{ row.reason || "Sin motivo registrado" }}</td>
                                    <td class="is-right">{{ currencyFormatter.format(row.totalAmount) }}</td>
                                </tr>
                                <tr v-if="!report.cancelledAppointmentsList.length">
                                    <td colspan="7" class="reports-empty reports-empty--cell">Sin citas canceladas en el período.</td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </article>

                <article class="surface-card reports-card">
                    <div class="reports-card__head">
                        <h4>Detalle de facturas anuladas</h4>
                        <span class="catalog-chip">{{ report.voidedSalesCount }} anulada(s)</span>
                    </div>
                    <div class="reports-table-wrap">
                        <table class="reports-table reports-table--compact">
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
                                </tr>
                            </thead>
                            <tbody>
                                <tr v-for="row in report.voidedSales" :key="row.id">
                                    <td>{{ formatDateTimeLabel(row.createdAt) }}</td>
                                    <td>{{ row.clientName }}</td>
                                    <td>{{ row.stylistName || "Venta directa" }}</td>
                                    <td>{{ billedByLabel(row) }}</td>
                                    <td>{{ row.paymentMethod }}</td>
                                    <td class="is-right">{{ row.itemsCount }}</td>
                                    <td class="is-right">{{ currencyFormatter.format(row.totalAmount) }}</td>
                                    <td>{{ row.reason || "Sin motivo registrado" }}</td>
                                </tr>
                                <tr v-if="!report.voidedSales.length">
                                    <td colspan="8" class="reports-empty reports-empty--cell">Sin facturas anuladas en el período.</td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </article>
            </div>

            <article class="surface-card reports-card">
                <div class="reports-card__head">
                    <h4>Detalle de ventas</h4>
                    <span class="catalog-chip">{{ report.salesCount }} válida(s) · {{ report.voidedSalesCount }} anulada(s)</span>
                </div>
                <div class="reports-table-wrap">
                    <table class="reports-table reports-table--sales">
                        <thead>
                            <tr>
                                <th>Fecha</th>
                                <th>Cliente</th>
                                <th>Estilista</th>
                                <th>Facturado por</th>
                                <th>Método</th>
                                <th class="is-right">Ítems</th>
                                <th class="is-right">Subtotal</th>
                                <th class="is-right">ISV 15 %</th>
                                <th class="is-right">Total</th>
                                <th>Estado</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-for="row in report.sales" :key="row.id">
                                <td>{{ formatDateTimeLabel(row.createdAt) }}</td>
                                <td>{{ row.clientName }}</td>
                                <td>{{ row.stylistName || "Venta directa" }}</td>
                                <td>{{ billedByLabel(row) }}</td>
                                <td>{{ row.paymentMethod }}</td>
                                <td class="is-right">{{ row.itemsCount }}</td>
                                <td class="is-right">{{ currencyFormatter.format(row.subtotalAmount) }}</td>
                                <td class="is-right">{{ currencyFormatter.format(row.taxAmount) }}</td>
                                <td class="is-right">{{ currencyFormatter.format(row.totalAmount) }}</td>
                                <td>
                                    <span class="catalog-chip" :class="{ 'catalog-chip--off': row.status === 'Anulada' }">
                                        {{ row.status }}
                                    </span>
                                </td>
                            </tr>
                            <tr v-if="!report.sales.length">
                                <td colspan="10" class="reports-empty reports-empty--cell">Sin ventas registradas en el período seleccionado.</td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </article>
        </template>

        <p v-else class="catalog-state">Todavía no hay datos para mostrar.</p>
    </section>
</template>


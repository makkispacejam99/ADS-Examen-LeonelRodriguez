<script setup>
import { computed, ref, watch } from "vue";
import { createSale } from "../../services/billingService";
import ClientForm from "../catalog/ClientForm.vue";
import SaleLines from "./SaleLines.vue";
import SaleReceipt from "./SaleReceipt.vue";
import SelectField from "../ui/SelectField.vue";

const props = defineProps({
    clients: { type: Array, required: true },
    services: { type: Array, required: true },
    products: { type: Array, required: true },
    appointments: { type: Array, required: true },
    preset: { type: Object, default: null }
});

const emit = defineEmits(["saved", "preset-used"]);

const PAYMENT_METHODS = ["Efectivo", "Tarjeta", "Transferencia"];

const currency = new Intl.NumberFormat("es-HN", {
    style: "currency",
    currency: "HNL",
    minimumFractionDigits: 2
});

const clients = ref([...props.clients]);
const step = defineModel("step", { type: Number, default: 1 });
const formError = ref("");
const isSaving = ref(false);
const showClientForm = ref(false);
const completedSale = ref(null);
const completedStylist = ref("");

const form = ref(emptyForm());
const selectedServiceId = ref("");
const selectedProductId = ref("");
const selectedAppointmentId = ref("");

const activeClients = computed(() => clients.value.filter((c) => c.isActive));
const activeServices = computed(() => props.services.filter((s) => s.isActive));
const activeProducts = computed(() =>
    props.products.filter((p) => p.isActive && p.salePrice > 0 && p.currentStock > 0)
);

const clientOptions = computed(() =>
    activeClients.value.map((c) => ({ value: String(c.id), label: c.fullName }))
);

const serviceOptions = computed(() =>
    activeServices.value.map((s) => ({
        value: String(s.id),
        label: `${s.name} · ${currency.format(s.price)}`
    }))
);

const productOptions = computed(() =>
    activeProducts.value.map((p) => ({
        value: String(p.id),
        label: `${p.name} · ${currency.format(p.salePrice)} · stock ${p.currentStock}`
    }))
);

const appointmentOptions = computed(() =>
    props.appointments.map((a) => ({
        value: String(a.id),
        label: `${a.clientName} · ${a.stylistName || "Sin estilista"} · ${a.details?.length || 0} servicio(s)`
    }))
);

const lines = computed(() =>
    form.value.items.map((line) => {
        if (line.serviceId) {
            const service = props.services.find((s) => s.id === line.serviceId);
            return { ...line, name: service?.name ?? "", price: service?.price ?? 0, type: "Servicio" };
        }
        const product = props.products.find((p) => p.id === line.productId);
        return {
            ...line,
            name: product?.name ?? "",
            price: product?.salePrice ?? 0,
            type: "Producto",
            stock: product?.currentStock ?? 0
        };
    })
);

const subtotal = computed(() =>
    Math.round(lines.value.reduce((sum, l) => sum + l.price * l.quantity, 0) * 100) / 100
);
const tax = computed(() => Math.round(subtotal.value * 0.15 * 100) / 100);
const total = computed(() => Math.round((subtotal.value + tax.value) * 100) / 100);

const amountReceived = computed(() => {
    const value = Number(form.value.amountReceived);
    return Number.isFinite(value) ? Math.round(value * 100) / 100 : 0;
});

const change = computed(() => Math.round((amountReceived.value - total.value) * 100) / 100);
const isCash = computed(() => form.value.paymentMethod === "Efectivo");

function emptyForm() {
    return {
        clientId: "",
        paymentMethod: "Efectivo",
        amountReceived: "",
        paymentReference: "",
        notes: "",
        items: []
    };
}

function lineKey(line) {
    return line.serviceId ? `s-${line.serviceId}` : `p-${line.productId}`;
}

function applyAppointment(appointment, goToDetail = false) {
    form.value.clientId = String(appointment.clientId);
    form.value.items = (appointment.details || []).map((d) => ({
        serviceId: d.serviceId,
        productId: null,
        quantity: d.quantity || 1
    }));
    selectedAppointmentId.value = String(appointment.id);
    completedStylist.value = "";
    if (goToDetail && form.value.items.length) step.value = 2;
}

function clearAppointment() {
    selectedAppointmentId.value = "";
    form.value.items = [];
    form.value.clientId = "";
    completedStylist.value = "";
}

function handleAppointmentChange(value) {
    const id = Number(value);
    const found = props.appointments.find((a) => a.id === id);
    if (found) applyAppointment(found);
    else clearAppointment();
}

function addService() {
    const id = Number(selectedServiceId.value);
    if (!id || form.value.items.some((l) => l.serviceId === id)) return;
    form.value.items.push({ serviceId: id, productId: null, quantity: 1 });
    selectedServiceId.value = "";
}

function addProduct() {
    const id = Number(selectedProductId.value);
    if (!id || form.value.items.some((l) => l.productId === id)) return;
    form.value.items.push({ serviceId: null, productId: id, quantity: 1 });
    selectedProductId.value = "";
}

function addItemFromSelect() {
    if (selectedServiceId.value) addService();
    else if (selectedProductId.value) addProduct();
}

function changeQuantity(line, delta) {
    const current = form.value.items.find((l) => lineKey(l) === lineKey(line));
    if (!current) return;
    const next = current.quantity + delta;
    if (next < 1 || next > 10) return;
    if (current.productId) {
        const product = props.products.find((p) => p.id === current.productId);
        if (product && next > product.currentStock) {
            formError.value = `Stock insuficiente para "${product.name}". Disponible: ${product.currentStock}.`;
            return;
        }
    }
    current.quantity = next;
}

function removeLine(line) {
    form.value.items = form.value.items.filter((l) => lineKey(l) !== lineKey(line));
}

function handleClientSaved(client) {
    clients.value = [...clients.value, client];
    form.value.clientId = String(client.id);
    showClientForm.value = false;
}

function validateStep() {
    formError.value = "";
    if (step.value === 1 && !form.value.clientId) {
        formError.value = "Elegí un cliente para continuar.";
        return false;
    }
    if (step.value === 2 && !form.value.items.length) {
        formError.value = "Agregá al menos un servicio o producto.";
        return false;
    }
    return true;
}

function nextStep() {
    if (validateStep()) step.value = Math.min(3, step.value + 1);
}

function prevStep() {
    formError.value = "";
    step.value = Math.max(1, step.value - 1);
}

function goToStep(target) {
    if (target < step.value) prevStep();
    else nextStep();
}

defineExpose({ goToStep });

function validate() {
    if (!form.value.clientId) return "Elegí un cliente para la venta.";
    if (!form.value.items.length) return "Agregá al menos un servicio o producto.";
    if (isCash.value) {
        if (!amountReceived.value || amountReceived.value <= 0) return "Indicá el monto recibido en efectivo.";
        if (change.value < 0) {
            return `El monto recibido (${currency.format(amountReceived.value)}) no alcanza para el total (${currency.format(total.value)}).`;
        }
    } else if (!form.value.paymentReference.trim()) {
        return `Indicá la referencia o comprobante para pagos con ${form.value.paymentMethod}.`;
    }
    return "";
}

function findAppointmentStylist(appointmentId) {
    if (!appointmentId) return "";
    const found = props.appointments.find((a) => a.id === Number(appointmentId));
    return found?.stylistName || "";
}

function resetForm() {
    step.value = 1;
    form.value = emptyForm();
    selectedServiceId.value = "";
    selectedProductId.value = "";
    selectedAppointmentId.value = "";
}

function startNewSale() {
    completedSale.value = null;
    completedStylist.value = "";
    resetForm();
}

async function submit() {
    if (step.value < 3) {
        nextStep();
        return;
    }
    const message = validate();
    if (message) {
        formError.value = message;
        return;
    }

    isSaving.value = true;
    formError.value = "";

    try {
        const sale = await createSale({
            appointmentId: selectedAppointmentId.value ? Number(selectedAppointmentId.value) : null,
            clientId: Number(form.value.clientId),
            paymentMethod: form.value.paymentMethod,
            amountReceived: isCash.value ? amountReceived.value : total.value,
            paymentReference: form.value.paymentReference.trim() || null,
            notes: form.value.notes.trim(),
            items: form.value.items.map((l) => ({
                serviceId: l.serviceId || null,
                productId: l.productId || null,
                quantity: l.quantity
            }))
        });

        completedSale.value = sale;
        completedStylist.value = sale.stylistName || findAppointmentStylist(sale.appointmentId);
        resetForm();
        emit("saved", sale);
    } catch (error) {
        formError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}

watch(
    () => props.preset,
    (value) => {
        if (value) {
            applyAppointment(value, true);
            emit("preset-used");
        }
    },
    { immediate: true }
);

watch([total, amountReceived, isCash], () => {
    if (isCash.value && amountReceived.value && change.value < 0) {
        formError.value = `El monto recibido (${currency.format(amountReceived.value)}) no alcanza para el total (${currency.format(total.value)}).`;
    }
});
</script>

<template>
    <ClientForm v-if="showClientForm" @saved="handleClientSaved" @cancel="showClientForm = false" />

    <form v-else class="pos-card surface-card" @submit.prevent="submit">
        <p v-if="formError" class="catalog-form__error" role="alert">{{ formError }}</p>

        <div v-if="step === 1" class="pos-section">
            <h2 class="pos-section__title">Origen</h2>
            <div class="catalog-form__field">
                <label class="catalog-form__label" for="pos-appointment">Cobrar desde cita</label>
                <div class="appointment-picker">
                    <SelectField id="pos-appointment"
                                 v-model="selectedAppointmentId"
                                 placeholder="Venta directa (sin cita)"
                                 :options="appointmentOptions"
                                 @change="handleAppointmentChange" />
                    <button v-if="selectedAppointmentId" type="button" class="pill-btn pill-btn--ghost" @click="clearAppointment">
                        Quitar cita
                    </button>
                </div>
                <span class="catalog-form__hint">Si elegís una cita, se precargan cliente y servicios. El cobro marca la cita como completada.</span>
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="pos-client">Cliente</label>
                <div class="appointment-picker">
                    <SelectField id="pos-client"
                                 v-model="form.clientId"
                                 placeholder="Elegí un cliente"
                                 :options="clientOptions"
                                 :disabled="Boolean(selectedAppointmentId)" />
                    <button type="button" class="pill-btn pill-btn--ghost" @click="showClientForm = true">
                        <span class="material-symbols-rounded" aria-hidden="true">person_add</span>
                        Nuevo cliente
                    </button>
                </div>
                <span v-if="selectedAppointmentId" class="catalog-form__hint">El cliente viene de la cita seleccionada.</span>
            </div>
        </div>

        <SaleLines v-if="step === 2" :lines="lines" :service-options="serviceOptions" :product-options="productOptions" v-model:service-id="selectedServiceId" v-model:product-id="selectedProductId" :currency="currency" @add="addItemFromSelect" @change-quantity="changeQuantity" @remove="removeLine" />

        <div v-if="step === 3" class="pos-section">
            <h2 class="pos-section__title">Pago</h2>

            <div class="pos-payment-row">
                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="pos-method">Método de pago</label>
                    <SelectField id="pos-method"
                                 v-model="form.paymentMethod"
                                 :options="PAYMENT_METHODS.map((m) => ({ value: m, label: m }))" />
                </div>

                <div v-if="isCash" class="catalog-form__field">
                    <label class="catalog-form__label" for="pos-received">Monto recibido (L.)</label>
                    <input id="pos-received"
                           v-model="form.amountReceived"
                           class="field-input"
                           type="number"
                           min="0"
                           step="0.01"
                           inputmode="decimal"
                           placeholder="0.00" />
                </div>

                <div v-else class="catalog-form__field">
                    <label class="catalog-form__label" for="pos-reference">Referencia</label>
                    <input id="pos-reference"
                           v-model="form.paymentReference"
                           class="field-input"
                           type="text"
                           maxlength="80"
                           placeholder="Número de comprobante o autorización" />
                </div>
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="pos-notes">Notas</label>
                <textarea id="pos-notes"
                          v-model="form.notes"
                          class="field-input"
                          rows="2"
                          maxlength="300"
                          placeholder="Nota interna de la venta (opcional)"></textarea>
            </div>
        </div>

        <div v-if="lines.length && step >= 2" class="appointment-totals pos-totals">
            <dl class="appointment-totals__list">
                <div class="appointment-totals__row">
                    <dt>Subtotal</dt>
                    <dd>{{ currency.format(subtotal) }}</dd>
                </div>
                <div class="appointment-totals__row">
                    <dt>ISV (15 %)</dt>
                    <dd>{{ currency.format(tax) }}</dd>
                </div>
                <div class="appointment-totals__row appointment-totals__row--grand">
                    <dt>Total</dt>
                    <dd>{{ currency.format(total) }}</dd>
                </div>
                <div v-if="isCash && amountReceived" class="appointment-totals__row" :class="{ 'pos-change--neg': change < 0 }">
                    <dt>Cambio</dt>
                    <dd>{{ currency.format(change) }}</dd>
                </div>
            </dl>
        </div>

        <div class="catalog-form__actions">
            <button v-if="step > 1" type="button" class="pill-btn pill-btn--ghost" :disabled="isSaving" @click="prevStep">Atrás</button>
            <button v-else type="button" class="pill-btn pill-btn--ghost" :disabled="isSaving" @click="resetForm">Limpiar</button>
            <button type="submit" class="pill-btn pill-btn--primary" :disabled="isSaving || (step === 3 && !lines.length)">
                <template v-if="step < 3">
                    Continuar
                    <span class="material-symbols-rounded" aria-hidden="true">arrow_forward</span>
                </template>
                <template v-else>
                    <span class="material-symbols-rounded" aria-hidden="true">point_of_sale</span>
                    {{ isSaving ? "Cobrando..." : "Cobrar" }}
                </template>
            </button>
        </div>
    </form>

    <SaleReceipt v-if="completedSale"
                 :sale="completedSale"
                 :stylist-name="completedStylist"
                 @close="completedSale = null"
                 @new-sale="startNewSale" />
</template>

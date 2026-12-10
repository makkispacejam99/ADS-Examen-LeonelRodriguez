<script setup>
import { onMounted, ref, watch } from "vue";
import { SECTION_META } from "../../data/dashboard";
import { getAppointments } from "../../services/appointmentService";
import { getProducts } from "../../services/billingService";
import { getClients } from "../../services/clientService";
import { getServices } from "../../services/catalogService";
import SaleForm from "./SaleForm.vue";
import SaleHistoryPanel from "./SaleHistoryPanel.vue";

const props = defineProps({
    user: { type: Object, required: true },
    preset: { type: Object, default: null }
});

const emit = defineEmits(["preset-used"]);

const STEPS = ["Cliente", "Detalle", "Pago"];

const TABS = [
    { id: "cobro", label: "Cobro" },
    { id: "facturacion", label: "Facturación" }
];

const meta = SECTION_META.pos;

const activeTab = ref("cobro");
const historyRef = ref(null);

const step = ref(1);
const saleFormRef = ref(null);

const clients = ref([]);
const services = ref([]);
const products = ref([]);
const pendingAppointments = ref([]);
const isLoading = ref(true);
const loadError = ref("");

function goToStep(target) {
    saleFormRef.value?.goToStep(target);
}

function pending(list) {
    return (list || []).filter((a) => a.status !== "Cancelada" && a.status !== "Completada");
}

async function loadCatalog() {
    isLoading.value = true;
    loadError.value = "";

    try {
        const [clientList, serviceList, productList, appointmentList] = await Promise.all([
            getClients(),
            getServices(),
            getProducts(),
            getAppointments()
        ]);

        clients.value = clientList;
        services.value = serviceList;
        products.value = productList;
        pendingAppointments.value = pending(appointmentList);
    } catch (error) {
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

const salesVersion = ref(0);

async function refreshAfterSale() {
    salesVersion.value += 1;
    try {
        const [productList, appointmentList] = await Promise.all([getProducts(), getAppointments()]);
        products.value = productList;
        pendingAppointments.value = pending(appointmentList);
    } catch {
        products.value = [];
    }
}

watch(() => props.preset, (value) => {
    if (value) activeTab.value = "cobro";
});

onMounted(loadCatalog);
</script>

<template>
    <section class="pos-layout" aria-label="Caja y facturación">
        <header class="agenda-page__head">
            <div class="agenda-page__heading">
                <span class="agenda-page__kicker">Caja</span>
                <h1>{{ meta.title }}</h1>
                <p class="agenda-page__subtitle">{{ meta.subtitle }}</p>
            </div>

            <ol v-if="activeTab === 'cobro' && !isLoading && !loadError" class="pos-steps">
                <li v-for="(label, index) in STEPS" :key="label" class="pos-step" :class="{ 'pos-step--active': step === index + 1, 'pos-step--done': step > index + 1 }">
                    <button type="button" class="pos-step__btn" :aria-current="step === index + 1 ? 'step' : undefined" @click="goToStep(index + 1)">
                        <span class="pos-step__num" :class="{ 'material-symbols-rounded': step > index + 1 }">{{ step > index + 1 ? "check" : index + 1 }}</span>
                        <span class="pos-step__label">{{ label }}</span>
                    </button>
                </li>
            </ol>
        </header>

        <nav class="catalog-workspace__tabs pos-tabs" aria-label="Caja y facturación">
            <button v-for="tab in TABS"
                    :key="tab.id"
                    type="button"
                    class="catalog-tab"
                    :class="{ 'catalog-tab--active': activeTab === tab.id }"
                    :aria-current="activeTab === tab.id ? 'page' : undefined"
                    @click="activeTab = tab.id">
                {{ tab.label }}
            </button>
        </nav>

        <p v-if="isLoading" class="catalog-state">Cargando caja...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="loadCatalog">Reintentar</button>
        </div>

        <SaleForm v-else-if="activeTab === 'cobro'"
                  ref="saleFormRef"
                  v-model:step="step"
                  :clients="clients"
                  :services="services"
                  :products="products"
                  :appointments="pendingAppointments"
                  :preset="preset"
                  @saved="refreshAfterSale"
                  @preset-used="emit('preset-used')" />

        <SaleHistoryPanel v-else :refresh-key="salesVersion" />
    </section>
</template>

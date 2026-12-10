<script setup>
import { computed, ref } from "vue";
import { SECTION_META } from "../data/dashboard";
import { canManageInventory } from "../services/authService";
import SubTabs from "./ui/SubTabs.vue";
import ProductsPanel from "./inventory/ProductsPanel.vue";
import RestocksPanel from "./inventory/RestocksPanel.vue";
import SuppliersPanel from "./inventory/SuppliersPanel.vue";

const props = defineProps({
    user: {
        type: Object,
        required: true
    }
});

const TABS = [
    { id: "productos", label: "Productos" },
    { id: "proveedores", label: "Proveedores" },
    { id: "reposiciones", label: "Reposiciones" }
];

const meta = SECTION_META.inventario;
const activeTab = ref("productos");
const productsVersion = ref(0);
const restocksVersion = ref(0);
const presetProduct = ref(null);

const canManage = computed(() => canManageInventory(props.user.role));

function handleRestockRequest(product) {
    presetProduct.value = product ? { ...product } : null;
    activeTab.value = "reposiciones";
}

function handleRestockChanged() {
    productsVersion.value += 1;
    restocksVersion.value += 1;
}

function clearPreset() {
    presetProduct.value = null;
}
</script>

<template>
    <section class="catalog-workspace" aria-label="Inventario del salón">
        <header class="catalog-workspace__head">
            <div class="catalog-workspace__heading">
                <span class="catalog-workspace__kicker">Inventario</span>
                <h1>{{ meta.title }}</h1>
                <p class="catalog-workspace__subtitle">{{ meta.subtitle }}</p>
            </div>

            <SubTabs v-model="activeTab" :tabs="TABS" label="Secciones del inventario" />
        </header>

        <p v-if="!canManage" class="catalog-state catalog-state--error" role="alert">
            Tu rol no tiene acceso a la administración de inventario.
        </p>

        <template v-else>
            <ProductsPanel v-if="activeTab === 'productos'"
                           :refresh-key="productsVersion"
                           @restock="handleRestockRequest" />
            <SuppliersPanel v-else-if="activeTab === 'proveedores'"
                            :refresh-key="restocksVersion" />
            <RestocksPanel v-else
                           :refresh-key="restocksVersion"
                           :preset-product="presetProduct"
                           @changed="handleRestockChanged"
                           @create-requested="clearPreset" />
        </template>
    </section>
</template>

<style scoped>
    .catalog-workspace__heading {
        min-width: 0;
    }

    .catalog-workspace__kicker {
        display: inline-flex;
        margin-bottom: 0.3rem;
        padding: 0.18rem 0.6rem;
        border-radius: var(--radius-pill);
        background-color: var(--tone-sand);
        color: var(--tone-ink);
        font-size: 0.74rem;
        font-weight: 700;
    }

    .catalog-workspace__heading h1 {
        font-size: clamp(1.5rem, 2.2vw, 1.9rem);
        line-height: 1.1;
    }

    .catalog-workspace__subtitle {
        margin-top: 0.2rem;
        color: var(--text-secondary);
        font-size: 0.85rem;
    }
</style>

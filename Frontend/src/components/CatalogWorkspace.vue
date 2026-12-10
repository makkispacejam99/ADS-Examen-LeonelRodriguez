<script setup>
import { computed, ref } from "vue";
import { SECTION_META } from "../data/dashboard";
import { canManageCatalogs, canManageClients } from "../services/authService";
import CategoriesPanel from "./catalog/CategoriesPanel.vue";
import ClientsPanel from "./catalog/ClientsPanel.vue";
import ServicesPanel from "./catalog/ServicesPanel.vue";

const props = defineProps({
    user: {
        type: Object,
        required: true
    }
});

const TABS = [
    { id: "categorias", label: "Categorías" },
    { id: "servicios", label: "Servicios" },
    { id: "clientes", label: "Clientes" }
];

const meta = SECTION_META.catalogos;
const isStylist = props.user.role === "Estilista";

const canManage = computed(() => canManageCatalogs(props.user.role));
const canClients = computed(() => canManageClients(props.user.role));

const visibleTabs = computed(() =>
    TABS.filter((tab) => {
        if (isStylist) {
            return tab.id === "categorias" || tab.id === "servicios";
        }
        if (tab.id === "clientes") {
            return canClients.value;
        }
        return true;
    })
);

const activeTab = ref(visibleTabs.value[0]?.id || "categorias");
</script>

<template>
    <section class="catalog-workspace" aria-label="Catálogo del salón">
        <header class="catalog-workspace__head">
            <div class="catalog-workspace__heading">
                <span class="catalog-workspace__kicker">Catálogo</span>
                <h1>{{ meta.title }}</h1>
                <p class="catalog-workspace__subtitle">{{ meta.subtitle }}</p>
            </div>

            <nav class="catalog-workspace__tabs" aria-label="Secciones del catálogo">
                <button v-for="tab in visibleTabs"
                        :key="tab.id"
                        type="button"
                        class="catalog-tab"
                        :class="{ 'catalog-tab--active': activeTab === tab.id }"
                        :aria-current="activeTab === tab.id ? 'page' : undefined"
                        @click="activeTab = tab.id">
                    {{ tab.label }}
                </button>
            </nav>
        </header>

        <CategoriesPanel v-if="activeTab === 'categorias'" :can-manage="canManage" />
        <ServicesPanel v-else-if="activeTab === 'servicios'" :can-manage="canManage" />
        <ClientsPanel v-else-if="activeTab === 'clientes'" :can-manage="canClients" />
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

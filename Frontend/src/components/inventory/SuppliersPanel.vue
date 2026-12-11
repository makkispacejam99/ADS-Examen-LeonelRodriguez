<script setup>
import { computed, onMounted, onUnmounted, ref, watch } from "vue";
import { getSuppliers } from "../../services/inventoryService";
import SupplierForm from "./SupplierForm.vue";
import SuccessDialog from "../ui/SuccessDialog.vue";

const props = defineProps({
    refreshKey: { type: Number, default: 0 }
});

const items = ref([]);
const search = ref("");
const listVersion = ref(0);
const isLoading = ref(true);
const loadError = ref("");
const showForm = ref(false);
const editingItem = ref(null);
const showSuccess = ref(false);
const successTitle = ref("Guardado correctamente");
const successMessage = ref("");

let searchTimerId = null;

const visibleItems = computed(() => {
    const term = search.value.trim().toLowerCase();

    if (!term) {
        return items.value;
    }

    return items.value.filter((item) =>
        [item.name, item.contactName, item.email, item.phone]
            .some((value) => (value || "").toLowerCase().includes(term))
    );
});

async function load() {
    isLoading.value = true;
    loadError.value = "";

    try {
        items.value = await getSuppliers();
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
    successTitle.value = wasEditing ? "Proveedor actualizado" : "Proveedor creado";
    successMessage.value = name
        ? (wasEditing ? `Se guardaron los cambios de ${name}.` : `Se creó el proveedor ${name}.`)
        : "El proveedor se guardó correctamente.";
    showSuccess.value = true;
}

watch(search, () => {
    window.clearTimeout(searchTimerId);
    searchTimerId = window.setTimeout(() => {
        listVersion.value += 1;
    }, 150);
    void listVersion;
});

watch(() => props.refreshKey, (value, oldValue) => {
    if (value !== oldValue) load();
});

onMounted(load);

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
                       placeholder="Buscar proveedor..."
                       aria-label="Buscar proveedor" />
            </label>

            <button type="button" class="pill-btn pill-btn--primary" @click="openCreate">
                <span class="material-symbols-rounded" aria-hidden="true">add</span>
                Nuevo proveedor
            </button>
        </div>

        <p v-if="isLoading" class="catalog-state">Cargando proveedores...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="load">Reintentar</button>
        </div>

        <p v-else-if="!items.length" class="catalog-state">
            {{ search.trim() ? "No encontramos proveedores con ese texto." : "Todavía no hay proveedores registrados." }}
        </p>

        <p v-else-if="!visibleItems.length" class="catalog-state">
            No hay proveedores con ese texto.
        </p>

        <div v-else class="catalog-list">
            <article v-for="(item, index) in visibleItems"
                     :key="`${item.id}-${listVersion}`"
                     class="catalog-card catalog-appear"
                     :style="{ animationDelay: `${index * 40}ms` }">
                <header class="catalog-card__head">
                    <h3 class="catalog-card__title">{{ item.name }}</h3>
                    <span class="catalog-chip" :class="item.isActive ? 'catalog-chip--ok' : 'catalog-chip--off'">
                        {{ item.isActive ? "Activo" : "Inactivo" }}
                    </span>
                </header>

                <p v-if="item.contactName" class="catalog-card__text">{{ item.contactName }}</p>
                <p v-if="item.phone" class="catalog-card__text">{{ item.phone }}</p>
                <p v-if="item.email" class="catalog-card__text">{{ item.email }}</p>

                <div class="catalog-card__foot">
                    <span class="catalog-chip">{{ item.productsCount }} producto(s)</span>

                    <div class="catalog-card__actions">
                        <button type="button"
                                class="catalog-icon-btn"
                                :aria-label="`Editar ${item.name}`"
                                title="Editar"
                                @click="openEdit(item)">
                            <span class="material-symbols-rounded" aria-hidden="true">edit</span>
                        </button>
                    </div>
                </div>
            </article>
        </div>

        <SupplierForm v-if="showForm"
                      :supplier="editingItem"
                      @close="showForm = false; editingItem = null"
                      @saved="handleSaved" />

        <SuccessDialog v-if="showSuccess"
                       :title="successTitle"
                       :message="successMessage"
                       @close="showSuccess = false" />
    </section>
</template>

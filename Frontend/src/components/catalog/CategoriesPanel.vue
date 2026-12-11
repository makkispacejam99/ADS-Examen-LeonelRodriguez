<script setup>
import { computed, onMounted, onUnmounted, ref, watch } from "vue";
import {
    createCategory,
    deleteCategory,
    getCategories,
    updateCategory
} from "../../services/catalogService";
import ConfirmDialog from "../ui/ConfirmDialog.vue";
import ModalShell from "../ui/ModalShell.vue";
import SuccessDialog from "../ui/SuccessDialog.vue";

const props = defineProps({
    canManage: {
        type: Boolean,
        default: false
    }
});

const items = ref([]);
const search = ref("");
const isLoading = ref(true);
const loadError = ref("");
const actionError = ref("");
const formError = ref("");
const isSaving = ref(false);
const showForm = ref(false);
const editingId = ref(null);
const deleteTarget = ref(null);
const showSuccess = ref(false);
const successTitle = ref("Guardado correctamente");
const successMessage = ref("");
const form = ref(emptyForm());

let searchTimerId = null;

const formTitle = computed(() => (editingId.value ? "Editar categoría" : "Nueva categoría"));

function emptyForm() {
    return { name: "", description: "" };
}

async function load() {
    isLoading.value = true;
    loadError.value = "";

    try {
        items.value = await getCategories(search.value.trim());
    } catch (error) {
        items.value = [];
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

function openCreate() {
    editingId.value = null;
    form.value = emptyForm();
    formError.value = "";
    showForm.value = true;
}

function openEdit(item) {
    editingId.value = item.id;
    form.value = { name: item.name, description: item.description };
    formError.value = "";
    showForm.value = true;
}

function validateForm() {
    const name = form.value.name.trim();
    const description = form.value.description.trim();

    if (name.length < 3 || name.length > 80) {
        return "El nombre debe tener entre 3 y 80 caracteres.";
    }

    if (description.length < 5 || description.length > 250) {
        return "La descripción debe tener entre 5 y 250 caracteres.";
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
        const payload = {
            name: form.value.name.trim(),
            description: form.value.description.trim()
        };

        const wasEditing = Boolean(editingId.value);
        const name = payload.name;

        if (editingId.value) {
            await updateCategory(editingId.value, payload);
        } else {
            await createCategory(payload);
        }

        showForm.value = false;
        await load();
        successTitle.value = wasEditing ? "Categoría actualizada" : "Categoría creada";
        successMessage.value = wasEditing ? `Se guardaron los cambios de ${name}.` : `Se creó la categoría ${name}.`;
        showSuccess.value = true;
    } catch (error) {
        formError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}

async function confirmDelete() {
    const target = deleteTarget.value;

    if (!target) {
        return;
    }

    isSaving.value = true;
    actionError.value = "";

    try {
        await deleteCategory(target.id);
        deleteTarget.value = null;
        await load();
    } catch (error) {
        deleteTarget.value = null;
        actionError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}

watch(search, () => {
    window.clearTimeout(searchTimerId);
    searchTimerId = window.setTimeout(load, 250);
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
                       placeholder="Buscar categoría..."
                       aria-label="Buscar categoría" />
            </label>

            <button v-if="props.canManage"
                    type="button"
                    class="pill-btn pill-btn--primary"
                    @click="openCreate">
                <span class="material-symbols-rounded" aria-hidden="true">add</span>
                Nueva categoría
            </button>
        </div>

        <p v-if="actionError" class="catalog-alert" role="alert">{{ actionError }}</p>

        <p v-if="isLoading" class="catalog-state">Cargando categorías...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="load">Reintentar</button>
        </div>

        <p v-else-if="!items.length" class="catalog-state">
            {{ search.trim() ? "No encontramos categorías con ese texto." : "Todavía no hay categorías registradas." }}
        </p>

        <div v-else class="catalog-list">
            <article v-for="item in items" :key="item.id" class="catalog-card">
                <header class="catalog-card__head">
                    <h3 class="catalog-card__title">{{ item.name }}</h3>
                </header>

                <p class="catalog-card__text">{{ item.description }}</p>

                <div class="catalog-card__foot">
                    <span class="catalog-chip">Categoría</span>

                    <div v-if="props.canManage" class="catalog-card__actions">
                        <button type="button"
                                class="catalog-icon-btn"
                                :aria-label="`Editar ${item.name}`"
                                title="Editar"
                                @click="openEdit(item)">
                            <span class="material-symbols-rounded" aria-hidden="true">edit</span>
                        </button>
                        <button type="button"
                                class="catalog-icon-btn catalog-icon-btn--danger"
                                :aria-label="`Eliminar ${item.name}`"
                                title="Eliminar"
                                @click="deleteTarget = item">
                            <span class="material-symbols-rounded" aria-hidden="true">delete</span>
                        </button>
                    </div>
                </div>
            </article>
        </div>

        <ModalShell v-if="showForm" :title="formTitle" @close="showForm = false">
            <form class="catalog-form" @submit.prevent="submit">
                <p v-if="formError" class="catalog-form__error" role="alert">{{ formError }}</p>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="category-name">Nombre</label>
                    <input id="category-name"
                           v-model="form.name"
                           class="field-input"
                           type="text"
                           maxlength="80" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="category-description">Descripción</label>
                    <input id="category-description"
                           v-model="form.description"
                           class="field-input"
                           type="text"
                           maxlength="250" />
                </div>

                <div class="catalog-form__actions">
                    <button type="button" class="pill-btn pill-btn--ghost" :disabled="isSaving" @click="showForm = false">
                        Cancelar
                    </button>
                    <button type="submit" class="pill-btn pill-btn--primary" :disabled="isSaving">
                        {{ isSaving ? "Guardando..." : "Guardar" }}
                    </button>
                </div>
            </form>
        </ModalShell>

        <ConfirmDialog v-if="deleteTarget"
                       title="Eliminar categoría"
                       :message="`¿Seguro que querés eliminar '${deleteTarget.name}'? Esta acción no se puede deshacer.`"
                       :busy="isSaving"
                       @confirm="confirmDelete"
                       @cancel="deleteTarget = null" />

        <SuccessDialog v-if="showSuccess"
                       :title="successTitle"
                       :message="successMessage"
                       @close="showSuccess = false" />
    </section>
</template>

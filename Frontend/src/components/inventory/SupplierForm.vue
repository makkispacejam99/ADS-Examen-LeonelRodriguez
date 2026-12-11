<script setup>
import { computed, ref } from "vue";
import { createSupplier, updateSupplier } from "../../services/inventoryService";
import ModalShell from "../ui/ModalShell.vue";

const props = defineProps({
    supplier: {
        type: Object,
        default: null
    }
});

const emit = defineEmits(["close", "saved"]);

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

const formError = ref("");
const isSaving = ref(false);
const form = ref(createForm(props.supplier));

const formTitle = computed(() => (props.supplier ? "Editar proveedor" : "Nuevo proveedor"));

function createForm(supplier) {
    if (!supplier) {
        return {
            name: "",
            contactName: "",
            phone: "",
            email: "",
            isActive: true
        };
    }

    return {
        name: supplier.name,
        contactName: supplier.contactName || "",
        phone: supplier.phone || "",
        email: supplier.email || "",
        isActive: supplier.isActive
    };
}

function validateForm() {
    const name = form.value.name.trim();
    const email = form.value.email.trim();

    if (name.length < 2 || name.length > 120) {
        return "El nombre debe tener entre 2 y 120 caracteres.";
    }

    if (email && !EMAIL_PATTERN.test(email)) {
        return "El correo electrónico del proveedor no tiene un formato válido.";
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
            contactName: form.value.contactName.trim() || null,
            phone: form.value.phone.trim() || null,
            email: form.value.email.trim() || null,
            isActive: form.value.isActive
        };

        if (props.supplier) {
            await updateSupplier(props.supplier.id, payload);
        } else {
            await createSupplier(payload);
        }

        emit("saved");
    } catch (error) {
        formError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}
</script>

<template>
    <ModalShell :title="formTitle" @close="emit('close')">
        <form class="catalog-form" @submit.prevent="submit">
            <p v-if="formError" class="catalog-form__error" role="alert">{{ formError }}</p>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="supplier-name">Nombre</label>
                <input id="supplier-name" v-model="form.name" class="field-input" type="text" maxlength="120" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="supplier-contact">Persona de contacto</label>
                <input id="supplier-contact" v-model="form.contactName" class="field-input" type="text" maxlength="120" />
            </div>

            <div class="catalog-form__row">
                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="supplier-phone">Teléfono</label>
                    <input id="supplier-phone"
                           v-model="form.phone"
                           class="field-input"
                           type="tel"
                           maxlength="25"
                           placeholder="+504 9999-9999" />
                    <span class="catalog-form__hint">Escribí el número con código de país y guion, por ejemplo +504 9999-9999.</span>
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="supplier-email">Correo</label>
                    <input id="supplier-email"
                           v-model="form.email"
                           class="field-input"
                           type="email"
                           maxlength="120"
                           placeholder="proveedor@correo.com" />
                </div>
            </div>

            <label v-if="props.supplier" class="catalog-check">
                <input v-model="form.isActive" type="checkbox" />
                Proveedor activo
            </label>

            <div class="catalog-form__actions">
                <button type="button" class="pill-btn pill-btn--ghost" :disabled="isSaving" @click="emit('close')">
                    Cancelar
                </button>
                <button type="submit" class="pill-btn pill-btn--primary" :disabled="isSaving">
                    {{ isSaving ? "Guardando..." : "Guardar" }}
                </button>
            </div>
        </form>
    </ModalShell>
</template>

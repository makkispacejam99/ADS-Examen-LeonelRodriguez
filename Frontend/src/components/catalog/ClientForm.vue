<script setup>
import { computed, ref } from "vue";
import { createClient, updateClient } from "../../services/clientService";

const props = defineProps({
    client: {
        type: Object,
        default: null
    }
});

const emit = defineEmits(["saved", "cancel"]);

const PHONE_PATTERN = /^\+504\s?\d{4}-?\d{4}$/;
const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

const isEditing = computed(() => Boolean(props.client));
const formError = ref("");
const isSaving = ref(false);
const form = ref(buildForm(props.client));

function buildForm(client) {
    return {
        fullName: client?.fullName || "",
        phone: client?.phone || "",
        email: client?.email || "",
        isActive: client?.isActive ?? true
    };
}

function validate() {
    const fullName = form.value.fullName.trim();
    const phone = form.value.phone.trim();
    const email = form.value.email.trim();

    if (fullName.length < 2 || fullName.length > 120) {
        return "El nombre debe tener entre 2 y 120 caracteres.";
    }

    if (!PHONE_PATTERN.test(phone)) {
        return "El teléfono debe tener formato hondureño: +504 9999-9999.";
    }

    if (!EMAIL_PATTERN.test(email) || email.length > 120) {
        return "El correo electrónico no tiene un formato válido.";
    }

    return "";
}

async function submit() {
    const message = validate();

    if (message) {
        formError.value = message;
        return;
    }

    isSaving.value = true;
    formError.value = "";

    try {
        const payload = {
            fullName: form.value.fullName.trim(),
            phone: form.value.phone.trim(),
            email: form.value.email.trim(),
            isActive: form.value.isActive
        };

        const saved = props.client
            ? await updateClient(props.client.id, payload)
            : await createClient(payload);

        emit("saved", saved);
    } catch (error) {
        formError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}
</script>

<template>
    <form class="catalog-form" @submit.prevent="submit">
        <p v-if="formError" class="catalog-form__error" role="alert">{{ formError }}</p>

        <div class="catalog-form__field">
            <label class="catalog-form__label" for="client-name">Nombre completo</label>
            <input id="client-name" v-model="form.fullName" class="field-input" type="text" maxlength="120" />
        </div>

        <div class="catalog-form__field">
            <label class="catalog-form__label" for="client-phone">Teléfono</label>
            <input id="client-phone"
                   v-model="form.phone"
                   class="field-input"
                   type="tel"
                   maxlength="25"
                   placeholder="+504 9999-9999" />
            <span class="catalog-form__hint">Formato hondureño: +504 9999-9999.</span>
        </div>

        <div class="catalog-form__field">
            <label class="catalog-form__label" for="client-email">Correo electrónico</label>
            <input id="client-email"
                   v-model="form.email"
                   class="field-input"
                   type="email"
                   maxlength="120"
                   placeholder="cliente@correo.com" />
        </div>

        <label v-if="isEditing" class="catalog-check">
            <input v-model="form.isActive" type="checkbox" />
            Cliente activo
        </label>

        <div class="catalog-form__actions">
            <button type="button" class="pill-btn pill-btn--ghost" :disabled="isSaving" @click="emit('cancel')">
                Cancelar
            </button>
            <button type="submit" class="pill-btn pill-btn--primary" :disabled="isSaving">
                {{ isSaving ? "Guardando..." : "Guardar" }}
            </button>
        </div>
    </form>
</template>

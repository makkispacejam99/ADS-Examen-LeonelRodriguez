<script setup>
import { computed, ref } from "vue";
import { createUser, updateUser } from "../../services/userService";
import PhotoField from "../ui/PhotoField.vue";
import SelectField from "../ui/SelectField.vue";

const props = defineProps({
    user: {
        type: Object,
        default: null
    }
});

const emit = defineEmits(["saved", "cancel"]);

const ROLE_OPTIONS = [
    { value: "Administrador", label: "Administrador" },
    { value: "Gerente", label: "Gerente" },
    { value: "Recepcion", label: "Recepción" },
    { value: "Estilista", label: "Estilista" }
];

const isEditing = computed(() => Boolean(props.user));
const formTitle = computed(() => (isEditing.value ? "Editar usuario" : "Nuevo usuario"));

const error = ref("");
const isSaving = ref(false);
const form = ref(buildForm(props.user));

function buildForm(user) {
    return {
        fullName: user?.fullName || "",
        email: user?.email || "",
        password: "",
        newPassword: "",
        role: user?.role || "Recepcion",
        photoUrl: user?.photoUrl || "",
        isActive: user?.isActive ?? true
    };
}

function validate() {
    const fullName = form.value.fullName.trim();
    const email = form.value.email.trim();

    if (fullName.length < 3 || fullName.length > 120) {
        return "El nombre debe tener entre 3 y 120 caracteres.";
    }

    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
        return "Escribí un correo válido.";
    }

    if (!ROLE_OPTIONS.some((option) => option.value === form.value.role)) {
        return "Elegí un rol para el usuario.";
    }

    if (!isEditing.value && form.value.password.length < 8) {
        return "La contraseña debe tener al menos 8 caracteres.";
    }

    if (isEditing.value && form.value.newPassword && form.value.newPassword.length < 8) {
        return "La nueva contraseña debe tener al menos 8 caracteres.";
    }

    return "";
}

async function submit() {
    const message = validate();

    if (message) {
        error.value = message;
        return;
    }

    isSaving.value = true;
    error.value = "";

    try {
        const payload = {
            fullName: form.value.fullName.trim(),
            email: form.value.email.trim(),
            role: form.value.role,
            photoUrl: form.value.photoUrl || null
        };

        if (isEditing.value) {
            await updateUser(props.user.id, {
                ...payload,
                isActive: form.value.isActive,
                newPassword: form.value.newPassword || null
            });
            emit("saved", `Se guardaron los cambios de ${payload.fullName}.`);
        } else {
            await createUser({
                ...payload,
                password: form.value.password,
                isActive: form.value.isActive
            });
            emit("saved", `Se creó la cuenta de ${payload.fullName}.`);
        }
    } catch (saveError) {
        error.value = saveError.message;
    } finally {
        isSaving.value = false;
    }
}
</script>

<template>
    <form class="catalog-form" @submit.prevent="submit">
        <h3 class="user-form__title">{{ formTitle }}</h3>

        <p v-if="error" class="catalog-form__error" role="alert">{{ error }}</p>

        <PhotoField v-model="form.photoUrl" />

        <div class="catalog-form__field">
            <label class="catalog-form__label" for="user-name">Nombre completo</label>
            <input id="user-name"
                   v-model="form.fullName"
                   class="field-input"
                   type="text"
                   maxlength="120"
                   required />
        </div>

        <div class="catalog-form__field">
            <label class="catalog-form__label" for="user-email">Correo (usuario de acceso)</label>
            <input id="user-email"
                   v-model="form.email"
                   class="field-input"
                   type="email"
                   maxlength="120"
                   required />
        </div>

        <div class="catalog-form__field">
            <label class="catalog-form__label" for="user-role">Rol</label>
            <SelectField id="user-role" v-model="form.role" :options="ROLE_OPTIONS" />
        </div>

        <div class="catalog-form__field">
            <label class="catalog-form__label" for="user-password">
                {{ isEditing ? "Nueva contraseña" : "Contraseña inicial" }}
            </label>
            <input v-if="isEditing"
                   id="user-password"
                   v-model="form.newPassword"
                   class="field-input"
                   type="password"
                   autocomplete="new-password"
                   placeholder="Dejala vacía para no cambiarla" />
            <input v-else
                   id="user-password"
                   v-model="form.password"
                   class="field-input"
                   type="password"
                   autocomplete="new-password"
                   placeholder="Mínimo 8 caracteres"
                   required />
        </div>

        <label class="catalog-check">
            <input v-model="form.isActive" type="checkbox" />
            Usuario activo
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

<style scoped>
    .user-form__title {
        font-size: 1.05rem;
    }
</style>

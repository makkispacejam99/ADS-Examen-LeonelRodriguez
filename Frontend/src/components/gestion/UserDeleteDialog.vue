<script setup>
import { ref } from "vue";
import { deleteUser } from "../../services/userService";
import ModalShell from "../ui/ModalShell.vue";

const props = defineProps({
    user: {
        type: Object,
        required: true
    }
});

const emit = defineEmits(["deleted", "cancel"]);

const password = ref("");
const error = ref("");
const isDeleting = ref(false);

async function confirmDelete() {
    if (!password.value.trim()) {
        error.value = "Ingresá la contraseña del administrador para confirmar.";
        return;
    }

    isDeleting.value = true;
    error.value = "";

    try {
        await deleteUser(props.user.id, password.value);
        emit("deleted", props.user);
    } catch (requestError) {
        error.value = requestError.message;
    } finally {
        isDeleting.value = false;
    }
}
</script>

<template>
    <ModalShell title="Eliminar usuario" @close="emit('cancel')">
        <form class="catalog-form" @submit.prevent="confirmDelete">
            <p v-if="error" class="catalog-form__error" role="alert">{{ error }}</p>

            <p class="user-delete__text">
                ¿Eliminar la cuenta de <strong>{{ props.user.fullName }}</strong>?
                Esta acción no se puede deshacer. Sus citas quedan en el historial sin responsable.
            </p>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="delete-password">
                    Contraseña del administrador
                </label>
                <input id="delete-password"
                       v-model="password"
                       type="password"
                       class="field-input"
                       autocomplete="current-password"
                       placeholder="Escribí tu contraseña" />
                <span class="catalog-form__hint">
                    La pedimos para confirmar que quien elimina eres tú y evitar dejar sesiones abiertas.
                </span>
            </div>

            <div class="catalog-form__actions">
                <button type="button" class="pill-btn pill-btn--ghost" :disabled="isDeleting" @click="emit('cancel')">
                    Cancelar
                </button>
                <button type="submit" class="pill-btn pill-btn--ghost user-delete__danger" :disabled="isDeleting">
                    {{ isDeleting ? "Eliminando..." : "Eliminar usuario" }}
                </button>
            </div>
        </form>
    </ModalShell>
</template>

<style scoped>
    .user-delete__danger {
        color: var(--danger-text);
        border-color: var(--danger-text);
    }

    .user-delete__text {
        margin: 0;
        color: var(--text-primary);
        font-size: 0.92rem;
        line-height: 1.5;
    }
</style>

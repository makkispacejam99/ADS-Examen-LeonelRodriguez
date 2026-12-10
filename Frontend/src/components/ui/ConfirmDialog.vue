<script setup>
import ModalShell from "./ModalShell.vue";

defineProps({
    title: {
        type: String,
        default: "Confirmar acción"
    },
    message: {
        type: String,
        required: true
    },
    confirmLabel: {
        type: String,
        default: "Eliminar"
    },
    busy: {
        type: Boolean,
        default: false
    }
});

const emit = defineEmits(["confirm", "cancel"]);
</script>

<template>
    <ModalShell :title="title" @close="emit('cancel')">
        <p class="confirm-message">{{ message }}</p>

        <template #footer>
            <button type="button" class="pill-btn pill-btn--ghost" :disabled="busy" @click="emit('cancel')">
                Cancelar
            </button>
            <button type="button" class="pill-btn pill-btn--primary" :disabled="busy" @click="emit('confirm')">
                {{ busy ? "Procesando..." : confirmLabel }}
            </button>
        </template>
    </ModalShell>
</template>

<style scoped>
    .confirm-message {
        color: var(--text-secondary);
        font-size: 0.9rem;
        line-height: 1.5;
    }
</style>

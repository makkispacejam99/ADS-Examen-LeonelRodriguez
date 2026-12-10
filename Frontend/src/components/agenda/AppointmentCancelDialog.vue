<script setup>
import { computed, ref } from "vue";
import { formatTime12h } from "../../data/time";
import ModalShell from "../ui/ModalShell.vue";
import SelectField from "../ui/SelectField.vue";

const REASON_OPTIONS = [
    { value: "Ausencia", label: "Ausencia" },
    { value: "Reprogramacion", label: "Reprogramación" },
    { value: "Inconformidad", label: "Inconformidad" },
    { value: "Falla operativa", label: "Falla operativa" },
    { value: "Otro", label: "Otro" }
];

const props = defineProps({
    appointment: {
        type: Object,
        required: true
    },
    busy: {
        type: Boolean,
        default: false
    }
});

const emit = defineEmits(["confirm", "cancel"]);

const reason = ref("");
const justification = ref("");
const localError = ref("");

const summary = computed(() => {
    const serviceText = props.appointment.details
        .map((detail) => detail.serviceName)
        .filter(Boolean)
        .join(", ");

    return [
        props.appointment.clientName,
        formatTime12h(props.appointment.appointmentDate),
        serviceText
    ].filter(Boolean).join(" · ");
});

function submit() {
    if (!reason.value) {
        localError.value = "Elegí un motivo de cancelación.";
        return;
    }

    if (!justification.value.trim()) {
        localError.value = "Escribí la justificación de la cancelación.";
        return;
    }

    localError.value = "";
    emit("confirm", {
        cancellationReason: reason.value,
        cancellationNotes: justification.value.trim()
    });
}
</script>

<template>
    <ModalShell title="Cancelar cita"
                :subtitle="summary"
                @close="emit('cancel')">
        <form class="catalog-form" @submit.prevent="submit">
            <p v-if="localError" class="catalog-form__error" role="alert">{{ localError }}</p>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="cancel-reason">Motivo</label>
                <SelectField id="cancel-reason"
                             v-model="reason"
                             placeholder="Elegí un motivo"
                             :options="REASON_OPTIONS"
                             :disabled="props.busy" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="cancel-justification">Justificación</label>
                <textarea id="cancel-justification"
                          v-model="justification"
                          class="field-input cancel-dialog__textarea"
                          rows="4"
                          maxlength="500"
                          placeholder="Escribí por qué se cancela la cita"
                          :disabled="props.busy"></textarea>
                <span class="catalog-form__hint">La justificación escrita es obligatoria para cancelar una cita.</span>
            </div>

            <div class="catalog-form__actions">
                <button type="button" class="pill-btn pill-btn--ghost" :disabled="props.busy" @click="emit('cancel')">
                    Volver
                </button>
                <button type="submit" class="pill-btn pill-btn--primary" :disabled="props.busy">
                    {{ props.busy ? "Cancelando..." : "Sí, cancelar cita" }}
                </button>
            </div>
        </form>
    </ModalShell>
</template>

<style scoped>
    .cancel-dialog__textarea {
        resize: vertical;
        min-height: 88px;
    }
</style>

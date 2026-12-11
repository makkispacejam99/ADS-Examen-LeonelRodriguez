<script setup>
import SuccessDialog from "../ui/SuccessDialog.vue";

const emit = defineEmits(["close"]);
</script>

<template>
    <SuccessDialog title="Cita agendada"
                   message="La cita se registró correctamente y ya aparece en la agenda del día."
                   action-label="Volver a la agenda"
                   @close="emit('close')" />
</template>

<script setup>
import { computed } from "vue";
import ModalShell from "../ui/ModalShell.vue";

const props = defineProps({
    restock: { type: Object, required: true },
    pdfUrl: { type: String, default: "" }
});

const emit = defineEmits(["close"]);

const supplierLabel = computed(() => props.restock.supplierName || "el proveedor");
const contactLines = computed(() => [
    props.restock.supplierContact ? `Contacto: ${props.restock.supplierContact}` : "",
    props.restock.supplierPhone ? `Teléfono: ${props.restock.supplierPhone}` : "",
    props.restock.supplierEmail ? `Correo: ${props.restock.supplierEmail}` : ""
].filter(Boolean));
</script>

<template>
    <ModalShell title="Solicitud realizada" wide @close="emit('close')">
        <div class="restock-created">
            <div class="restock-created__title">
                <span class="restock-created__icon material-symbols-rounded" aria-hidden="true">description</span>
                <p><strong>Contactá a {{ supplierLabel }}</strong> y enviale el PDF para hacer la solicitud.</p>
            </div>

            <dl class="restock-created__detail">
                <div><dt>Producto</dt><dd>{{ restock.productName }}</dd></div>
                <div><dt>Cantidad</dt><dd>{{ restock.quantity }}</dd></div>
                <div><dt>Archivo</dt><dd>{{ restock.pdfFileName }}</dd></div>
            </dl>

            <p v-if="contactLines.length">
                <span v-for="line in contactLines" :key="line">{{ line }}<br /></span>
            </p>
            <p v-else>Usá el teléfono o correo que tengas del proveedor.</p>
        </div>

        <template #footer>
            <button type="button" class="pill-btn pill-btn--ghost" @click="emit('close')">Cerrar</button>
            <a v-if="pdfUrl"
               class="pill-btn pill-btn--primary restock-download"
               :href="pdfUrl"
               :download="restock.pdfFileName"><span class="material-symbols-rounded" aria-hidden="true">download</span> Descargar PDF</a>
        </template>
    </ModalShell>
</template>

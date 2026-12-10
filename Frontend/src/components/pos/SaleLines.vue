<script setup>
import SelectField from "../ui/SelectField.vue";

defineProps({
    lines: { type: Array, required: true },
    serviceOptions: { type: Array, required: true },
    productOptions: { type: Array, required: true },
    serviceId: { type: String, default: "" },
    productId: { type: String, default: "" },
    currency: { type: Object, required: true }
});

const emit = defineEmits(["update:serviceId", "update:productId", "add", "change-quantity", "remove"]);
</script>

<template>
    <div class="pos-section">
        <h2 class="pos-section__title">Detalle</h2>

        <div class="pos-add-row">
            <div class="catalog-form__field">
                <label class="catalog-form__label" for="pos-service">Servicio</label>
                <SelectField id="pos-service" :model-value="serviceId" placeholder="Elegí un servicio" :options="serviceOptions" @update:model-value="emit('update:serviceId', $event)" />
            </div>
            <div class="catalog-form__field">
                <label class="catalog-form__label" for="pos-product">Producto</label>
                <SelectField id="pos-product" :model-value="productId" placeholder="Elegí un producto" :options="productOptions" @update:model-value="emit('update:productId', $event)" />
            </div>
            <button type="button" class="pill-btn pill-btn--ghost pos-add-btn" @click="emit('add')">
                <span class="material-symbols-rounded" aria-hidden="true">add</span>
                Agregar
            </button>
        </div>

        <ul v-if="lines.length" class="appointment-lines">
            <li v-for="line in lines" :key="line.serviceId ? `s-${line.serviceId}` : `p-${line.productId}`" class="appointment-line">
                <div class="appointment-line__info">
                    <p class="appointment-line__name">{{ line.name }}</p>
                    <p class="appointment-line__meta">
                        {{ line.type }} · {{ currency.format(line.price) }}
                        <template v-if="line.type === 'Producto'"> · stock {{ line.stock }}</template>
                    </p>
                </div>

                <div class="appointment-line__qty">
                    <button type="button" class="catalog-icon-btn" :aria-label="`Quitar una unidad de ${line.name}`" @click="emit('change-quantity', line, -1)">
                        <span class="material-symbols-rounded" aria-hidden="true">remove</span>
                    </button>
                    <span>{{ line.quantity }}</span>
                    <button type="button" class="catalog-icon-btn" :aria-label="`Agregar una unidad de ${line.name}`" @click="emit('change-quantity', line, 1)">
                        <span class="material-symbols-rounded" aria-hidden="true">add</span>
                    </button>
                </div>

                <span class="pos-line-total">{{ currency.format(line.price * line.quantity) }}</span>

                <button type="button" class="catalog-icon-btn catalog-icon-btn--danger" :aria-label="`Quitar ${line.name}`" @click="emit('remove', line)">
                    <span class="material-symbols-rounded" aria-hidden="true">close</span>
                </button>
            </li>
        </ul>

        <p v-else class="catalog-state">Todavía no agregaste servicios ni productos.</p>
    </div>
</template>

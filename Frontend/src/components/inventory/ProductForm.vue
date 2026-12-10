<script setup>
import { computed, ref } from "vue";
import { createProduct, updateProduct } from "../../services/inventoryService";
import ModalShell from "../ui/ModalShell.vue";
import SelectField from "../ui/SelectField.vue";

const props = defineProps({
    product: {
        type: Object,
        default: null
    },
    suppliers: {
        type: Array,
        default: () => []
    }
});

const emit = defineEmits(["close", "saved"]);

const CATEGORY_OPTIONS = [
    { value: "Insumo", label: "Insumo" },
    { value: "Venta", label: "Venta" },
    { value: "Ambos", label: "Ambos" }
];

const formError = ref("");
const isSaving = ref(false);
const form = ref(createForm(props.product));

const formTitle = computed(() => (props.product ? "Editar producto" : "Nuevo producto"));

const supplierOptions = computed(() =>
    props.suppliers.map((supplier) => ({ value: String(supplier.id), label: supplier.name }))
);

function createForm(product) {
    if (!product) {
        return {
            name: "",
            category: "Insumo",
            currentStock: "",
            minimumStock: "",
            unitCost: "",
            salePrice: "",
            supplierId: "",
            isActive: true
        };
    }

    return {
        name: product.name,
        category: product.category || "Insumo",
        currentStock: String(product.currentStock ?? ""),
        minimumStock: String(product.minimumStock ?? ""),
        unitCost: String(product.unitCost ?? ""),
        salePrice: String(product.salePrice ?? ""),
        supplierId: String(product.supplierId ?? ""),
        isActive: product.isActive
    };
}

function validateForm() {
    const name = form.value.name.trim();
    const currentStock = Number(form.value.currentStock);
    const minimumStock = Number(form.value.minimumStock);
    const unitCost = Number(form.value.unitCost);
    const salePrice = Number(form.value.salePrice);

    if (name.length < 2 || name.length > 120) {
        return "El nombre debe tener entre 2 y 120 caracteres.";
    }

    if (!form.value.supplierId) {
        return "Elegí un proveedor para el producto.";
    }

    if (!Number.isInteger(currentStock) || currentStock < 0) {
        return "El stock actual debe ser un número entero mayor o igual a 0.";
    }

    if (!Number.isInteger(minimumStock) || minimumStock < 0) {
        return "El stock mínimo debe ser un número entero mayor o igual a 0.";
    }

    if (!Number.isFinite(unitCost) || unitCost < 0) {
        return "El costo unitario no puede ser negativo.";
    }

    if (!Number.isFinite(salePrice) || salePrice < 0) {
        return "El precio de venta no puede ser negativo.";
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
            category: form.value.category,
            currentStock: Number(form.value.currentStock),
            minimumStock: Number(form.value.minimumStock),
            unitCost: Number(form.value.unitCost),
            salePrice: Number(form.value.salePrice),
            supplierId: Number(form.value.supplierId),
            isActive: form.value.isActive
        };

        if (props.product) {
            await updateProduct(props.product.id, payload);
        } else {
            await createProduct(payload);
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
                <label class="catalog-form__label" for="product-name">Nombre</label>
                <input id="product-name" v-model="form.name" class="field-input" type="text" maxlength="120" />
            </div>

            <div class="catalog-form__row">
                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="product-category">Categoría</label>
                    <SelectField id="product-category"
                                 v-model="form.category"
                                 placeholder="Elegí una categoría"
                                 :options="CATEGORY_OPTIONS" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="product-supplier">Proveedor</label>
                    <SelectField id="product-supplier"
                                 v-model="form.supplierId"
                                 placeholder="Elegí un proveedor"
                                 :options="supplierOptions" />
                </div>
            </div>

            <div class="catalog-form__row">
                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="product-stock">Stock actual</label>
                    <input id="product-stock"
                           v-model="form.currentStock"
                           class="field-input"
                           type="number"
                           min="0"
                           step="1" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="product-minimum">Stock mínimo</label>
                    <input id="product-minimum"
                           v-model="form.minimumStock"
                           class="field-input"
                           type="number"
                           min="0"
                           step="1" />
                </div>
            </div>

            <div class="catalog-form__row">
                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="product-cost">Costo unitario (L.)</label>
                    <input id="product-cost"
                           v-model="form.unitCost"
                           class="field-input"
                           type="number"
                           min="0"
                           step="0.01" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="product-price">Precio de venta (L.)</label>
                    <input id="product-price"
                           v-model="form.salePrice"
                           class="field-input"
                           type="number"
                           min="0"
                           step="0.01" />
                </div>
            </div>

            <label v-if="props.product" class="catalog-check">
                <input v-model="form.isActive" type="checkbox" />
                Producto activo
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

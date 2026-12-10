<script setup>
import { computed, ref } from "vue";
import { createService, updateService } from "../../services/catalogService";
import ModalShell from "../ui/ModalShell.vue";
import SelectField from "../ui/SelectField.vue";

const props = defineProps({
    service: {
        type: Object,
        default: null
    },
    categories: {
        type: Array,
        default: () => []
    }
});

const emit = defineEmits(["close", "saved"]);

const currency = new Intl.NumberFormat("es-HN", {
    style: "currency",
    currency: "HNL",
    minimumFractionDigits: 2
});

const formError = ref("");
const isSaving = ref(false);
const form = ref(createForm(props.service));

const formTitle = computed(() => (props.service ? "Editar servicio" : "Nuevo servicio"));

const categoryOptions = computed(() =>
    props.categories.map((category) => ({ value: String(category.id), label: category.name }))
);

const formTax = computed(() => Math.round(Number(form.value.price || 0) * 0.15 * 100) / 100);

const formTotal = computed(() => Math.round((Number(form.value.price || 0) + formTax.value) * 100) / 100);

// Llena el formulario con el servicio elegido o con valores vacíos.
function createForm(service) {
    if (!service) {
        return {
            name: "",
            description: "",
            price: "",
            durationMinutes: "30",
            categoryId: "",
            isActive: true
        };
    }

    return {
        name: service.name,
        description: service.description,
        price: String(service.price),
        durationMinutes: String(service.durationMinutes),
        categoryId: String(service.categoryId),
        isActive: service.isActive
    };
}

function validateForm() {
    const name = form.value.name.trim();
    const description = form.value.description.trim();
    const price = Number(form.value.price);
    const duration = Number(form.value.durationMinutes);

    if (name.length < 3 || name.length > 100) {
        return "El nombre debe tener entre 3 y 100 caracteres.";
    }

    if (description.length < 5 || description.length > 250) {
        return "La descripción debe tener entre 5 y 250 caracteres.";
    }

    if (!Number.isFinite(price) || price <= 0) {
        return "El precio base debe ser mayor a L. 0.00.";
    }

    if (!Number.isInteger(duration) || duration < 10 || duration > 480) {
        return "La duración debe estar entre 10 y 480 minutos.";
    }

    if (!form.value.categoryId) {
        return "Elegí una categoría para el servicio.";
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
            description: form.value.description.trim(),
            price: Number(form.value.price),
            durationMinutes: Number(form.value.durationMinutes),
            categoryId: Number(form.value.categoryId),
            isActive: form.value.isActive
        };

        if (props.service) {
            await updateService(props.service.id, payload);
        } else {
            await createService(payload);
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
                <label class="catalog-form__label" for="service-name">Nombre</label>
                <input id="service-name" v-model="form.name" class="field-input" type="text" maxlength="100" />
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="service-description">Descripción</label>
                <input id="service-description"
                       v-model="form.description"
                       class="field-input"
                       type="text"
                       maxlength="250" />
            </div>

            <div class="catalog-form__row">
                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="service-category">Categoría</label>
                    <SelectField id="service-category"
                                 v-model="form.categoryId"
                                 placeholder="Elegí una categoría"
                                 :options="categoryOptions" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="service-duration">Duración (min)</label>
                    <input id="service-duration"
                           v-model="form.durationMinutes"
                           class="field-input"
                           type="number"
                           min="10"
                           max="480"
                           step="5" />
                </div>
            </div>

            <div class="catalog-form__field">
                <label class="catalog-form__label" for="service-price">Precio base (L.)</label>
                <input id="service-price"
                       v-model="form.price"
                       class="field-input"
                       type="number"
                       min="0.01"
                       step="0.01" />
                <span class="catalog-form__hint">
                    ISV {{ currency.format(formTax) }} · Total {{ currency.format(formTotal) }}
                </span>
            </div>

            <label v-if="props.service" class="catalog-check">
                <input v-model="form.isActive" type="checkbox" />
                Servicio activo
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

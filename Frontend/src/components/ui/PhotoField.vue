<script setup>
import { ref } from "vue";

const props = defineProps({
    modelValue: {
        type: String,
        default: ""
    },
    label: {
        type: String,
        default: "Foto de perfil"
    }
});

const emit = defineEmits(["update:modelValue"]);

const MAX_LENGTH = 400000;
const SIZE = 256;

const inputElement = ref(null);
const error = ref("");

function openPicker() {
    inputElement.value?.click();
}

function clearPhoto() {
    error.value = "";
    emit("update:modelValue", "");
}

async function handleFile(event) {
    const file = event.target.files?.[0];
    event.target.value = "";

    if (!file) {
        return;
    }

    if (!file.type.startsWith("image/")) {
        error.value = "Elegí un archivo de imagen.";
        return;
    }

    error.value = "";

    try {
        const dataUrl = await resizeToSquare(file);

        if (dataUrl.length > MAX_LENGTH) {
            error.value = "La imagen es muy pesada. Elegí otra más liviana.";
            return;
        }

        emit("update:modelValue", dataUrl);
    } catch {
        error.value = "No se pudo leer la imagen.";
    }
}

function resizeToSquare(file) {
    return new Promise((resolve, reject) => {
        const reader = new FileReader();

        reader.onerror = () => reject(new Error("read"));
        reader.onload = () => {
            const image = new Image();

            image.onerror = () => reject(new Error("decode"));
            image.onload = () => {
                const side = Math.min(image.width, image.height);
                const canvas = document.createElement("canvas");
                canvas.width = SIZE;
                canvas.height = SIZE;

                const context = canvas.getContext("2d");
                context.drawImage(
                    image,
                    (image.width - side) / 2,
                    (image.height - side) / 2,
                    side,
                    side,
                    0,
                    0,
                    SIZE,
                    SIZE
                );

                resolve(canvas.toDataURL("image/jpeg", 0.82));
            };
            image.src = String(reader.result);
        };
        reader.readAsDataURL(file);
    });
}
</script>

<template>
    <div class="photo-field">
        <span class="photo-field__label">{{ label }}</span>

        <div class="photo-field__row">
            <span class="photo-field__preview">
                <img v-if="modelValue" :src="modelValue" alt="Foto de perfil" />
                <span v-else class="material-symbols-rounded" aria-hidden="true">person</span>
            </span>

            <div class="photo-field__actions">
                <button type="button" class="pill-btn pill-btn--ghost" @click="openPicker">
                    <span class="material-symbols-rounded" aria-hidden="true">photo_camera</span>
                    Subir foto
                </button>

                <button v-if="modelValue"
                        type="button"
                        class="photo-field__remove"
                        @click="clearPhoto">
                    Quitar
                </button>
            </div>
        </div>

        <p v-if="error" class="photo-field__error" role="alert">{{ error }}</p>

        <input ref="inputElement"
               class="photo-field__input"
               type="file"
               accept="image/*"
               @change="handleFile" />
    </div>
</template>

<style scoped>
    .photo-field {
        display: flex;
        flex-direction: column;
        gap: 0.45rem;
    }

    .photo-field__label {
        font-size: 0.8rem;
        font-weight: 600;
        color: var(--text-secondary);
    }

    .photo-field__row {
        display: flex;
        align-items: center;
        gap: 0.85rem;
    }

    .photo-field__preview {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 64px;
        height: 64px;
        flex-shrink: 0;
        overflow: hidden;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-pill);
        background: var(--icon-circle-bg);
        color: var(--icon-circle-text);
    }

    .photo-field__preview img {
        width: 100%;
        height: 100%;
        object-fit: cover;
    }

    .photo-field__preview .material-symbols-rounded {
        font-size: 30px;
    }

    .photo-field__actions {
        display: inline-flex;
        align-items: center;
        gap: 0.5rem;
        flex-wrap: wrap;
    }

    .photo-field__remove {
        padding: 0.3rem 0.65rem;
        border: none;
        border-radius: var(--radius-pill);
        background: transparent;
        color: var(--danger-text);
        font-family: var(--font-sans);
        font-size: 0.78rem;
        font-weight: 600;
        cursor: pointer;
    }

    .photo-field__remove:hover {
        background-color: var(--danger-bg);
    }

    .photo-field__error {
        margin: 0;
        color: var(--danger-text);
        font-size: 0.78rem;
    }

    .photo-field__input {
        display: none;
    }
</style>

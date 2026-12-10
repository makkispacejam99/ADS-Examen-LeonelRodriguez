<script setup>
import { computed, onMounted, ref } from "vue";
import { createUser, getUsers, updateUser } from "../../services/userService";
import ModalShell from "../ui/ModalShell.vue";
import SelectField from "../ui/SelectField.vue";

const ROLE_OPTIONS = [
    { value: "Administrador", label: "Administrador" },
    { value: "Gerente", label: "Gerente" },
    { value: "Recepcion", label: "Recepción" },
    { value: "Estilista", label: "Estilista" }
];

const STATUS_OPTIONS = [
    { value: "active", label: "Activos" },
    { value: "inactive", label: "Inactivos" }
];

const users = ref([]);
const statusFilter = ref([]);
const listVersion = ref(0);
const isLoading = ref(true);
const loadError = ref("");
const formError = ref("");
const isSaving = ref(false);
const showForm = ref(false);
const editingId = ref(null);
const form = ref(emptyForm());

const formTitle = computed(() => (editingId.value ? "Editar usuario" : "Nuevo usuario"));

const visibleUsers = computed(() => {
    const filtered = statusFilter.value.length
        ? users.value.filter((user) => statusFilter.value.includes(user.isActive ? "active" : "inactive"))
        : users.value;

    return [...filtered].sort((first, second) => first.fullName.localeCompare(second.fullName));
});

function emptyForm() {
    return {
        fullName: "",
        email: "",
        password: "",
        newPassword: "",
        role: "Recepcion",
        isActive: true
    };
}

async function load() {
    isLoading.value = true;
    loadError.value = "";

    try {
        users.value = await getUsers();
        listVersion.value += 1;
    } catch (error) {
        users.value = [];
        loadError.value = error.message;
    } finally {
        isLoading.value = false;
    }
}

function openCreate() {
    editingId.value = null;
    form.value = emptyForm();
    formError.value = "";
    showForm.value = true;
}

function openEdit(user) {
    editingId.value = user.id;
    form.value = {
        fullName: user.fullName,
        email: user.email,
        password: "",
        newPassword: "",
        role: user.role,
        isActive: user.isActive
    };
    formError.value = "";
    showForm.value = true;
}

function validateForm() {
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

    const password = editingId.value ? form.value.newPassword : form.value.password;

    if (!editingId.value && password.length < 8) {
        return "La contraseña debe tener al menos 8 caracteres.";
    }

    if (editingId.value && password && password.length < 8) {
        return "La nueva contraseña debe tener al menos 8 caracteres.";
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
        if (editingId.value) {
            await updateUser(editingId.value, {
                fullName: form.value.fullName.trim(),
                email: form.value.email.trim(),
                role: form.value.role,
                isActive: form.value.isActive,
                newPassword: form.value.newPassword || null
            });
        } else {
            await createUser({
                fullName: form.value.fullName.trim(),
                email: form.value.email.trim(),
                password: form.value.password,
                role: form.value.role,
                isActive: form.value.isActive
            });
        }

        showForm.value = false;
        await load();
    } catch (error) {
        formError.value = error.message;
    } finally {
        isSaving.value = false;
    }
}

function statusLabel(user) {
    return user.isActive ? "Activo" : "Inactivo";
}

onMounted(load);
</script>

<template>
    <section class="catalog-panel">
        <div class="catalog-toolbar">
            <h3>Usuarios del sistema</h3>

            <div class="catalog-toolbar__actions">
                <div class="users-filter">
                    <SelectField :model-value="statusFilter[0] || ''"
                                 :options="[{ value: '', label: 'Todos los estados' }, ...STATUS_OPTIONS]"
                                 @update:model-value="statusFilter = $event ? [$event] : []" />
                </div>

                <button type="button" class="pill-btn pill-btn--primary" @click="openCreate">
                    <span class="material-symbols-rounded" aria-hidden="true">person_add</span>
                    Nuevo usuario
                </button>
            </div>
        </div>

        <p v-if="isLoading" class="catalog-state">Cargando usuarios...</p>

        <div v-else-if="loadError" class="catalog-state catalog-state--error" role="alert">
            <p>{{ loadError }}</p>
            <button type="button" class="pill-btn pill-btn--ghost" @click="load">Reintentar</button>
        </div>

        <p v-else-if="!visibleUsers.length" class="catalog-state">
            No hay usuarios con el estado seleccionado.
        </p>

        <div v-else class="catalog-list">
            <article v-for="(user, index) in visibleUsers"
                     :key="`${user.id}-${listVersion}`"
                     class="catalog-card catalog-appear"
                     :style="{ animationDelay: `${index * 40}ms` }">
                <header class="catalog-card__head">
                    <h3 class="catalog-card__title">{{ user.fullName }}</h3>
                    <span class="catalog-chip" :class="user.isActive ? 'catalog-chip--ok' : 'catalog-chip--off'">
                        {{ statusLabel(user) }}
                    </span>
                </header>

                <p class="catalog-card__text">{{ user.email }}</p>

                <div class="catalog-card__foot">
                    <span class="catalog-chip">{{ user.role }}</span>

                    <button type="button"
                            class="catalog-icon-btn"
                            :aria-label="`Editar ${user.fullName}`"
                            title="Editar y cambiar contraseña"
                            @click="openEdit(user)">
                        <span class="material-symbols-rounded" aria-hidden="true">edit</span>
                    </button>
                </div>
            </article>
        </div>

        <ModalShell v-if="showForm" :title="formTitle" @close="showForm = false">
            <form class="catalog-form" @submit.prevent="submit">
                <p v-if="formError" class="catalog-form__error" role="alert">{{ formError }}</p>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="user-name">Nombre completo</label>
                    <input id="user-name" v-model="form.fullName" class="field-input" type="text" maxlength="120" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="user-email">Correo</label>
                    <input id="user-email" v-model="form.email" class="field-input" type="email" maxlength="120" />
                </div>

                <div class="catalog-form__field">
                    <label class="catalog-form__label" for="user-role">Rol</label>
                    <SelectField id="user-role" v-model="form.role" :options="ROLE_OPTIONS" />
                </div>

                <div v-if="!editingId" class="catalog-form__field">
                    <label class="catalog-form__label" for="user-password">Contraseña</label>
                    <input id="user-password"
                           v-model="form.password"
                           class="field-input"
                           type="password"
                           autocomplete="new-password"
                           placeholder="Mínimo 8 caracteres" />
                </div>

                <div v-else class="catalog-form__field">
                    <label class="catalog-form__label" for="user-new-password">Nueva contraseña</label>
                    <input id="user-new-password"
                           v-model="form.newPassword"
                           class="field-input"
                           type="password"
                           autocomplete="new-password"
                           placeholder="Dejalo vacío para no cambiarla" />

                    <label class="catalog-check">
                        <input v-model="form.isActive" type="checkbox" />
                        Usuario activo
                    </label>
                </div>

                <div class="catalog-form__actions">
                    <button type="button" class="pill-btn pill-btn--ghost" :disabled="isSaving" @click="showForm = false">
                        Cancelar
                    </button>
                    <button type="submit" class="pill-btn pill-btn--primary" :disabled="isSaving">
                        {{ isSaving ? "Guardando..." : "Guardar" }}
                    </button>
                </div>
            </form>
        </ModalShell>
    </section>
</template>

<style scoped>
    .users-filter {
        width: 190px;
    }
</style>

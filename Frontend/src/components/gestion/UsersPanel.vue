<script setup>
import { computed, onMounted, ref } from "vue";
import { getUsers, updateUser } from "../../services/userService";
import ModalShell from "../ui/ModalShell.vue";
import SelectField from "../ui/SelectField.vue";
import SuccessDialog from "../ui/SuccessDialog.vue";
import UserDeleteDialog from "./UserDeleteDialog.vue";
import UserForm from "./UserForm.vue";

const props = defineProps({
    currentUserId: {
        type: Number,
        default: 0
    }
});

const STATUS_OPTIONS = [
    { value: "", label: "Todos los estados" },
    { value: "active", label: "Activos" },
    { value: "inactive", label: "Inactivos" }
];

const users = ref([]);
const statusFilter = ref("");
const listVersion = ref(0);
const isLoading = ref(true);
const loadError = ref("");
const notice = ref("");
const showForm = ref(false);
const editingUser = ref(null);
const confirmUser = ref(null);
const deleteTarget = ref(null);
const isToggling = ref(false);
const toggleError = ref("");
const showSuccess = ref(false);
const successTitle = ref("Guardado correctamente");
const successMessage = ref("");

const activeRoleCounts = computed(() => {
    const counts = {};

    users.value.forEach((user) => {
        if (user.isActive) {
            counts[user.role] = (counts[user.role] || 0) + 1;
        }
    });

    return counts;
});

const visibleUsers = computed(() => {
    const filtered = statusFilter.value
        ? users.value.filter((user) => (user.isActive ? "active" : "inactive") === statusFilter.value)
        : users.value;

    return [...filtered].sort((first, second) => first.fullName.localeCompare(second.fullName));
});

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
    editingUser.value = null;
    showForm.value = true;
    notice.value = "";
}

function openEdit(user) {
    editingUser.value = user;
    showForm.value = true;
    notice.value = "";
}

async function handleSaved(message) {
    const wasEditing = Boolean(editingUser.value);
    showForm.value = false;
    editingUser.value = null;
    notice.value = "";
    await load();
    successTitle.value = wasEditing ? "Usuario actualizado" : "Usuario creado";
    successMessage.value = message || "El usuario se guardó correctamente.";
    showSuccess.value = true;
}

function isProtected(user) {
    const isCriticalRole = user.role === "Administrador" || user.role === "Gerente";

    return user.isActive && isCriticalRole && activeRoleCounts.value[user.role] === 1;
}

function toggleTitle(user) {
    if (isProtected(user)) {
        return `Es el último ${user.role.toLowerCase()} activo. Cambiá su rol antes de desactivar.`;
    }

    return user.isActive ? "Desactivar acceso" : "Activar acceso";
}

function openToggle(user) {
    toggleError.value = "";
    confirmUser.value = user;
    notice.value = "";
}

function isSelf(user) {
    return user.id === props.currentUserId;
}

function deleteTitle(user) {
    if (isSelf(user)) {
        return "No podés eliminar tu propia cuenta mientras la sesión está abierta.";
    }

    if (isProtected(user)) {
        return `Es el último ${user.role.toLowerCase()} activo. Cambiá su rol antes de eliminar.`;
    }

    return "Eliminar usuario";
}

function openDelete(user) {
    deleteTarget.value = user;
    notice.value = "";
}

function handleDeleted(user) {
    deleteTarget.value = null;
    notice.value = `Se eliminó la cuenta de ${user.fullName}.`;
    load();
}

async function confirmToggle() {
    const user = confirmUser.value;

    if (!user) {
        return;
    }

    isToggling.value = true;
    toggleError.value = "";

    try {
        await updateUser(user.id, {
            fullName: user.fullName,
            email: user.email,
            role: user.role,
            photoUrl: user.photoUrl || null,
            isActive: !user.isActive,
            newPassword: null
        });

        notice.value = user.isActive
            ? `Se desactivó el acceso de ${user.fullName}. Su historial se conserva.`
            : `Se activó el acceso de ${user.fullName}.`;

        confirmUser.value = null;
        await load();
    } catch (error) {
        toggleError.value = error.message;
    } finally {
        isToggling.value = false;
    }
}

function initials(user) {
    return user.fullName
        .split(" ")
        .filter(Boolean)
        .slice(0, 2)
        .map((part) => part[0].toUpperCase())
        .join("");
}

onMounted(load);
</script>

<template>
    <section class="catalog-panel">
        <div class="catalog-toolbar">
            <h3>Usuarios del sistema</h3>

            <div class="catalog-toolbar__actions">
                <div class="users-filter">
                    <SelectField v-model="statusFilter" :options="STATUS_OPTIONS" />
                </div>

                <button type="button" class="pill-btn pill-btn--primary" @click="openCreate">
                    <span class="material-symbols-rounded" aria-hidden="true">person_add</span>
                    Nuevo usuario
                </button>
            </div>
        </div>

        <p v-if="notice" class="users-notice" role="status">{{ notice }}</p>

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
                    <span class="user-avatar">
                        <img v-if="user.photoUrl" :src="user.photoUrl" :alt="`Foto de ${user.fullName}`" />
                        <span v-else>{{ initials(user) }}</span>
                    </span>

                    <div class="catalog-card__identity">
                        <h3 class="catalog-card__title">{{ user.fullName }}</h3>
                        <p class="catalog-card__text">{{ user.email }}</p>
                    </div>

                    <span class="catalog-chip" :class="user.isActive ? 'catalog-chip--ok' : 'catalog-chip--off'">
                        {{ user.isActive ? "Activo" : "Inactivo" }}
                    </span>
                </header>

                <div class="catalog-card__foot">
                    <span class="catalog-chip">{{ user.role }}</span>

                    <div class="users-actions">
                        <button type="button"
                                class="catalog-icon-btn"
                                :aria-label="`Editar ${user.fullName}`"
                                title="Editar datos, rol, foto o contraseña"
                                @click="openEdit(user)">
                            <span class="material-symbols-rounded" aria-hidden="true">edit</span>
                        </button>

                        <button type="button"
                                class="catalog-icon-btn"
                                :class="{ 'users-actions__danger': user.isActive && !isProtected(user) }"
                                :disabled="isProtected(user)"
                                :aria-label="`${user.isActive ? 'Desactivar' : 'Activar'} a ${user.fullName}`"
                                :title="toggleTitle(user)"
                                @click="openToggle(user)">
                            <span class="material-symbols-rounded" aria-hidden="true">
                                {{ user.isActive ? "person_off" : "person_check" }}
                            </span>
                        </button>

                        <button type="button"
                                class="catalog-icon-btn catalog-icon-btn--danger"
                                :disabled="isSelf(user) || isProtected(user)"
                                :aria-label="`Eliminar a ${user.fullName}`"
                                :title="deleteTitle(user)"
                                @click="openDelete(user)">
                            <span class="material-symbols-rounded" aria-hidden="true">delete</span>
                        </button>
                    </div>
                </div>
            </article>
        </div>

        <ModalShell v-if="showForm" title="Cuenta de usuario" @close="showForm = false">
            <UserForm :user="editingUser" @saved="handleSaved" @cancel="showForm = false" />
        </ModalShell>

        <ModalShell v-if="confirmUser" title="Confirmar cambio de acceso" @close="confirmUser = null">
            <div class="users-confirm">
                <p v-if="toggleError" class="catalog-form__error" role="alert">{{ toggleError }}</p>

                <p>
                    <template v-if="confirmUser.isActive">
                        ¿Desactivar el acceso de <strong>{{ confirmUser.fullName }}</strong>?
                        No va a poder iniciar sesión, pero su historial de citas y cobros se conserva.
                    </template>
                    <template v-else>
                        ¿Activar el acceso de <strong>{{ confirmUser.fullName }}</strong>?
                        Va a poder iniciar sesión otra vez con su rol actual.
                    </template>
                </p>

                <div class="catalog-form__actions">
                    <button type="button" class="pill-btn pill-btn--ghost" :disabled="isToggling" @click="confirmUser = null">
                        Cancelar
                    </button>
                    <button type="button" class="pill-btn pill-btn--primary" :disabled="isToggling" @click="confirmToggle">
                        {{ isToggling ? "Guardando..." : confirmUser.isActive ? "Desactivar" : "Activar" }}
                    </button>
                </div>
            </div>
        </ModalShell>

        <UserDeleteDialog v-if="deleteTarget"
                          :user="deleteTarget"
                          @deleted="handleDeleted"
                          @cancel="deleteTarget = null" />

        <SuccessDialog v-if="showSuccess"
                       :title="successTitle"
                       :message="successMessage"
                       @close="showSuccess = false" />
    </section>
</template>

<style scoped>
    .users-filter {
        width: 190px;
    }

    .users-notice {
        margin: 0;
        padding: 0.6rem 0.9rem;
        border-radius: var(--radius-control);
        background-color: var(--tone-sand);
        color: var(--tone-ink);
        font-size: 0.85rem;
        font-weight: 500;
    }

    .user-avatar {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 42px;
        height: 42px;
        flex-shrink: 0;
        overflow: hidden;
        border-radius: var(--radius-pill);
        background: var(--icon-circle-bg);
        color: var(--icon-circle-text);
        font-size: 0.85rem;
        font-weight: 700;
    }

    .user-avatar img {
        width: 100%;
        height: 100%;
        object-fit: cover;
    }

    .catalog-card__identity {
        flex: 1;
        min-width: 0;
    }

    .users-actions {
        display: inline-flex;
        align-items: center;
        gap: 0.4rem;
        flex-shrink: 0;
        margin-left: auto;
    }

    .users-actions .catalog-icon-btn {
        width: 30px;
        height: 30px;
    }

    .users-actions__danger {
        color: var(--icon-circle-soft-text);
    }

    .catalog-icon-btn:disabled {
        opacity: 0.4;
        cursor: not-allowed;
    }

    .users-confirm {
        display: flex;
        flex-direction: column;
        gap: 1rem;
    }

    .users-confirm p {
        margin: 0;
        color: var(--text-primary);
        font-size: 0.92rem;
        line-height: 1.5;
    }

    @media (max-width: 640px) {
        .users-filter {
            width: 100%;
        }
    }
</style>

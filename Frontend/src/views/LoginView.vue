<script setup>
import { ref } from "vue";
import { loginWithCredentials } from "../services/authService";

const props = defineProps({
    theme: {
        type: String,
        required: true
    },
    notice: {
        type: String,
        default: ""
    }
});

const emit = defineEmits(["authenticated", "toggle-theme"]);

const email = ref("");
const password = ref("");
const errorMessage = ref("");
const isSubmitting = ref(false);

async function handleSubmit() {
    errorMessage.value = "";
    isSubmitting.value = true;

    const result = await loginWithCredentials(email.value, password.value);
    isSubmitting.value = false;

    if (!result.ok) {
        errorMessage.value = result.message;
        return;
    }

    emit("authenticated", result.session);
}
</script>

<template>
    <main class="login-shell">
        <button type="button"
                class="theme-toggle"
                :aria-label="props.theme === 'dark' ? 'Activar modo claro' : 'Activar modo oscuro'"
                :title="props.theme === 'dark' ? 'Modo claro' : 'Modo oscuro'"
                @click="emit('toggle-theme')">
            <span class="material-symbols-rounded" aria-hidden="true">
                {{ props.theme === "dark" ? "light_mode" : "dark_mode" }}
            </span>
        </button>

        <section class="surface-card login-card" aria-label="Inicio de sesión">
            <div class="login-header">
                <span class="login-eyebrow">Acceso del equipo</span>
                <h1>Salón POS</h1>
                <p class="login-subtitle">
                    Ingresá con tu cuenta para acceder a las herramientas de tu rol.
                </p>
                <p v-if="props.notice" class="login-notice" role="status">
                    {{ props.notice }}
                </p>
            </div>

            <form class="login-form" novalidate @submit.prevent="handleSubmit">
                <div class="field-group">
                    <label for="login-email">Correo electrónico</label>
                    <input id="login-email"
                           v-model="email"
                           type="email"
                           class="field-input"
                           placeholder="nombre@salonpos.hn"
                           autocomplete="username"
                           autocapitalize="none"
                           spellcheck="false" />
                </div>

                <div class="field-group">
                    <label for="login-password">Contraseña</label>
                    <input id="login-password"
                           v-model="password"
                           type="password"
                           class="field-input"
                           placeholder="Ingresá tu contraseña"
                           autocomplete="current-password" />
                </div>

                <p v-if="errorMessage" class="error-banner" role="alert">
                    {{ errorMessage }}
                </p>

                <button type="submit"
                        class="pill-btn pill-btn--primary login-submit"
                        :disabled="isSubmitting">
                    {{ isSubmitting ? "Ingresando..." : "Iniciar sesión" }}
                </button>
            </form>
        </section>
    </main>
</template>

<style scoped>
    .login-shell {
        position: relative;
        display: grid;
        place-items: center;
        min-height: 100dvh;
        padding: 4.5rem 1.5rem 1.5rem;
    }

    .theme-toggle {
        position: fixed;
        top: 1.25rem;
        right: 1.25rem;
        z-index: 10;
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 44px;
        height: 44px;
        padding: 0;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-pill);
        background-color: var(--glass-bg);
        box-shadow: var(--glass-shadow);
        color: var(--text-primary);
        cursor: pointer;
        backdrop-filter: blur(16px) saturate(150%);
        -webkit-backdrop-filter: blur(16px) saturate(150%);
        transition: background-color 0.16s ease, color 0.16s ease;
    }

    .theme-toggle:hover {
        background-color: var(--bg-elevated);
    }

    .login-card {
        display: flex;
        flex-direction: column;
        gap: 1.4rem;
        width: 100%;
        max-width: 430px;
        padding: clamp(1.6rem, 4vw, 2.2rem);
    }

    .login-eyebrow {
        display: block;
        margin-bottom: 0.35rem;
        color: var(--accent-secondary);
        font-size: 0.76rem;
        font-weight: 700;
        letter-spacing: 0.08em;
        text-transform: uppercase;
    }

    .login-header h1 {
        font-size: clamp(1.9rem, 5vw, 2.3rem);
        line-height: 1.1;
    }

    .login-subtitle {
        margin-top: 0.5rem;
        color: var(--text-secondary);
        font-size: 0.92rem;
        line-height: 1.55;
    }

    .login-notice {
        margin-top: 0.6rem;
        padding: 0.55rem 0.8rem;
        border-radius: var(--radius-control);
        background-color: var(--bg-elevated);
        color: var(--text-secondary);
        font-size: 0.84rem;
        line-height: 1.4;
    }

    .login-form {
        display: flex;
        flex-direction: column;
        gap: 1rem;
    }

    .field-group {
        display: flex;
        flex-direction: column;
        gap: 0.4rem;
    }

    .field-group label {
        font-size: 0.86rem;
        font-weight: 600;
    }

    .error-banner {
        padding: 0.75rem 1rem;
        border: 1px solid color-mix(in srgb, var(--danger-text) 25%, transparent);
        border-radius: var(--radius-control);
        background-color: var(--danger-bg);
        color: var(--danger-text);
        font-size: 0.88rem;
        font-weight: 500;
        line-height: 1.45;
    }

    .login-submit {
        width: 100%;
        padding: 0.85rem 1.25rem;
        font-size: 0.98rem;
    }

    @media (max-width: 480px) {
        .login-shell {
            padding: 4.25rem 1rem 1rem;
        }

        .theme-toggle {
            top: 0.9rem;
            right: 0.9rem;
        }
    }
</style>

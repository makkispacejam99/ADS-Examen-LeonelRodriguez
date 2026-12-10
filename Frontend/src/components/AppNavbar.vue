<script setup>
import { computed, nextTick, onMounted, onUnmounted, ref, watch } from "vue";
import { getRoleLabel } from "../services/authService";

const props = defineProps({
    user: {
        type: Object,
        required: true
    },
    allowedSections: {
        type: Array,
        required: true
    },
    activeSection: {
        type: String,
        required: true
    },
    theme: {
        type: String,
        required: true
    }
});

const emit = defineEmits(["select-section", "toggle-theme", "logout"]);

const SECTION_CATALOG = [
    { id: "dashboard", label: "Dashboard", icon: "grid_view" },
    { id: "agenda", label: "Agenda", icon: "calendar_month" },
    { id: "pos", label: "Caja", icon: "point_of_sale" },
    { id: "catalogos", label: "Servicios", icon: "content_cut" },
    { id: "inventario", label: "Inventario", icon: "inventory_2" },
    { id: "gestion", label: "Gestión", icon: "admin_panel_settings" },
    { id: "horarios", label: "Mi horario", icon: "schedule" }
];

const visibleNavItems = computed(() =>
    SECTION_CATALOG.filter((item) => props.allowedSections.includes(item.id))
);

const roleLabel = computed(() => getRoleLabel(props.user.role));

const userInitials = computed(() =>
    props.user.name
        .split(" ")
        .filter(Boolean)
        .slice(0, 2)
        .map((part) => part[0].toUpperCase())
        .join("")
);
const isDark = computed(() => props.theme === "dark");

const now = ref(new Date());
const navElement = ref(null);
const indicatorLeft = ref(0);
const indicatorWidth = ref(0);
const indicatorReady = ref(false);

const pillElements = [];
let clockTimerId = null;
let navResizeObserver = null;

const hondurasTime = computed(() =>
    new Intl.DateTimeFormat("es-HN", {
        timeZone: "America/Tegucigalpa",
        hour: "numeric",
        minute: "2-digit",
        hour12: true
    }).format(now.value)
);

function setPillRef(element, index) {
    pillElements[index] = element;
}

function updateIndicator() {
    const index = visibleNavItems.value.findIndex((item) => item.id === props.activeSection);
    const pill = pillElements[index];

    if (!pill || !pill.offsetWidth) {
        indicatorReady.value = false;
        return;
    }

    indicatorLeft.value = pill.offsetLeft;
    indicatorWidth.value = pill.offsetWidth;
    indicatorReady.value = true;
}

function observeNavLayout() {
    if (typeof ResizeObserver === "undefined") {
        return;
    }

    navResizeObserver = new ResizeObserver(updateIndicator);

    if (navElement.value) {
        navResizeObserver.observe(navElement.value);
    }

    pillElements.forEach((pill) => {
        if (pill) {
            navResizeObserver.observe(pill);
        }
    });
}

watch(
    () => props.activeSection,
    async () => {
        await nextTick();
        updateIndicator();
    }
);

onMounted(() => {
    clockTimerId = window.setInterval(() => {
        now.value = new Date();
    }, 30000);

    nextTick(() => {
        updateIndicator();
        window.requestAnimationFrame(updateIndicator);
        observeNavLayout();
    });

    if (document.fonts?.ready) {
        document.fonts.ready.then(updateIndicator);
    }

    window.addEventListener("resize", updateIndicator);
    window.addEventListener("load", updateIndicator);
});

onUnmounted(() => {
    if (clockTimerId !== null) {
        window.clearInterval(clockTimerId);
    }
    window.removeEventListener("resize", updateIndicator);
    window.removeEventListener("load", updateIndicator);

    if (navResizeObserver) {
        navResizeObserver.disconnect();
    }
});
</script>

<template>
    <header class="topbar">
        <div class="topbar__side topbar__side--start">
            <div class="topbar__clock" title="Hora de Honduras">
                <span class="material-symbols-rounded" aria-hidden="true">schedule</span>
                <time class="topbar__clock-time">{{ hondurasTime }}</time>
            </div>
        </div>

        <nav ref="navElement" class="glass-nav" aria-label="Secciones principales">
            <span class="nav-frost"
                  :class="{ 'nav-frost--ready': indicatorReady }"
                  :style="{ transform: `translateX(${indicatorLeft}px)`, width: `${indicatorWidth}px` }"
                  aria-hidden="true"></span>

            <button v-for="(item, index) in visibleNavItems"
                    :key="item.id"
                    :ref="(element) => setPillRef(element, index)"
                    type="button"
                    class="nav-pill"
                    :class="{ 'nav-pill--active': props.activeSection === item.id }"
                    :aria-current="props.activeSection === item.id ? 'page' : undefined"
                    :title="item.label"
                    @click="emit('select-section', item.id)">
                <span class="material-symbols-rounded" aria-hidden="true">{{ item.icon }}</span>
                <span class="nav-pill__label">{{ item.label }}</span>
            </button>
        </nav>

        <div class="topbar__side topbar__side--end">
            <div class="user-card" title="Perfil en sesión">
                <span class="user-avatar" aria-hidden="true">
                    <img v-if="props.user.photoUrl" :src="props.user.photoUrl" alt="" />
                    <template v-else>{{ userInitials }}</template>
                </span>
                <div class="user-card__text">
                    <span class="user-card__name">{{ props.user.name }}</span>
                    <span class="user-card__role">{{ roleLabel }}</span>
                </div>
            </div>

            <div class="topbar__actions">
                <button type="button"
                        class="action-btn"
                        :aria-label="isDark ? 'Activar modo claro' : 'Activar modo oscuro'"
                        :title="isDark ? 'Modo claro' : 'Modo oscuro'"
                        @click="emit('toggle-theme')">
                    <span class="material-symbols-rounded" aria-hidden="true">
                        {{ isDark ? "light_mode" : "dark_mode" }}
                    </span>
                </button>

                <button type="button"
                        class="action-btn action-btn--exit"
                        aria-label="Cerrar sesión"
                        title="Cerrar sesión"
                        @click="emit('logout')">
                    <span class="material-symbols-rounded" aria-hidden="true">logout</span>
                </button>
            </div>
        </div>
    </header>
</template>

<style scoped src="../styles/app-navbar.css"></style>

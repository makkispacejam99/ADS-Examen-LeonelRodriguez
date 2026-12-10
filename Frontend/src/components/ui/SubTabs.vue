<script setup>
import { computed, nextTick, onMounted, onUnmounted, ref, watch } from "vue";

const props = defineProps({
    tabs: {
        type: Array,
        required: true
    },
    modelValue: {
        type: String,
        required: true
    },
    label: {
        type: String,
        default: "Secciones"
    },
    extraClass: {
        type: String,
        default: ""
    }
});

const emit = defineEmits(["update:modelValue"]);

const navElement = ref(null);
const indicatorLeft = ref(0);
const indicatorWidth = ref(0);
const indicatorReady = ref(false);

const pillElements = [];
let navResizeObserver = null;

const activeIndex = computed(() => props.tabs.findIndex((tab) => tab.id === props.modelValue));

function setPillRef(element, index) {
    pillElements[index] = element;
}

function updateIndicator() {
    const pill = pillElements[activeIndex.value];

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
    () => props.modelValue,
    async () => {
        await nextTick();
        updateIndicator();
    }
);

watch(
    () => props.tabs,
    async () => {
        await nextTick();
        if (navResizeObserver) {
            navResizeObserver.disconnect();
        }
        observeNavLayout();
        updateIndicator();
    }
);

onMounted(() => {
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
    window.removeEventListener("resize", updateIndicator);
    window.removeEventListener("load", updateIndicator);

    if (navResizeObserver) {
        navResizeObserver.disconnect();
    }
});
</script>

<template>
    <nav ref="navElement"
         class="catalog-workspace__tabs"
         :class="props.extraClass"
         :aria-label="props.label">
        <span class="subtab-frost"
              :class="{ 'subtab-frost--ready': indicatorReady }"
              :style="{ transform: `translateX(${indicatorLeft}px)`, width: `${indicatorWidth}px` }"
              aria-hidden="true"></span>

        <button v-for="(tab, index) in props.tabs"
                :key="tab.id"
                :ref="(element) => setPillRef(element, index)"
                type="button"
                class="catalog-tab"
                :class="{ 'catalog-tab--active': props.modelValue === tab.id }"
                :aria-current="props.modelValue === tab.id ? 'page' : undefined"
                @click="emit('update:modelValue', tab.id)">
            {{ tab.label }}
        </button>
    </nav>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref } from "vue";

const props = defineProps({
    user: {
        type: Object,
        required: true
    },
    meta: {
        type: Object,
        required: true
    },
    stats: {
        type: Object,
        required: true
    }
});

const cardRef = ref(null);
const isCentered = ref(false);
let observer = null;

const progressPercent = computed(() =>
    props.stats.appointmentsCount
        ? Math.round((props.stats.completedCount / props.stats.appointmentsCount) * 100)
        : 0
);

function measure() {
    const card = cardRef.value;
    if (!card) {
        return;
    }
    const isDesktop = window.innerWidth >= 981;
    const nearSquare = card.offsetHeight * 1.75 >= card.offsetWidth;
    isCentered.value = isDesktop && nearSquare;
}

onMounted(() => {
    measure();
    observer = new ResizeObserver(measure);
    if (cardRef.value) {
        observer.observe(cardRef.value);
    }
    window.addEventListener("resize", measure);
});

onBeforeUnmount(() => {
    if (observer) {
        observer.disconnect();
    }
    window.removeEventListener("resize", measure);
});
</script>

<template>
    <article ref="cardRef" class="surface-card overview-card" :class="{ 'overview-card--centered': isCentered }">
        <div class="overview-card__body">
            <h2>Hola, <span class="font-italic-accent">{{ props.user.name }}</span></h2>
            <p class="overview-copy">{{ props.meta.subtitle }}</p>

            <div class="overview-chips">
                <span class="overview-chip">
                    {{ props.stats.appointmentsCount }} citas
                </span>
                <span class="overview-chip overview-chip--sand">
                    {{ props.stats.inProgressCount }} en atención
                </span>
                <span class="overview-chip overview-chip--desktop">
                    {{ props.stats.completedCount }} completadas
                </span>
            </div>

            <div class="overview-progress" aria-label="Progreso de citas completadas de hoy">
                <div class="overview-progress__head">
                    <span>Progreso del día</span>
                    <strong>{{ progressPercent }}%</strong>
                </div>
                <span class="overview-progress__track">
                    <span class="overview-progress__fill" :style="{ width: `${progressPercent}%` }" />
                </span>
                <p class="overview-progress__note">
                    {{ props.stats.completedCount }} de {{ props.stats.appointmentsCount }} citas completadas
                </p>
            </div>
        </div>
    </article>
</template>

<style scoped>
    .overview-card{position:relative;display:flex;align-items:flex-start;overflow:hidden;padding:1.2rem 1.4rem}
    .overview-card__body{position:relative;z-index:1;display:flex;flex-direction:column;gap:.45rem;min-width:0;width:100%}
    .overview-card h2{font-size:clamp(1.35rem,2.1vw,1.75rem);line-height:1.15}
    .overview-copy{max-width:34ch;color:var(--text-secondary);font-size:.88rem;line-height:1.45}
    .overview-chips{display:flex;flex-wrap:wrap;gap:.45rem;margin-top:.15rem}
    .overview-chip{padding:.28rem .7rem;border-radius:var(--radius-pill);background-color:var(--icon-circle-soft-bg);color:var(--icon-circle-soft-text);font-size:.76rem;font-weight:700;white-space:nowrap}
    .overview-chip--sand{background-color:var(--tone-sand);color:var(--tone-ink)}
    .overview-chip--desktop{display:none}
    .overview-progress{display:flex;flex-direction:column;gap:.4rem;margin-top:.55rem;max-width:340px}
    .overview-progress__head{display:flex;align-items:baseline;justify-content:space-between;gap:.75rem;color:var(--text-secondary);font-size:.78rem;font-weight:700}
    .overview-progress__head strong{color:var(--text-primary);font-variant-numeric:tabular-nums}
    .overview-progress__track{height:10px;border-radius:var(--radius-pill);background-color:color-mix(in srgb,var(--text-primary) 8%,transparent);overflow:hidden}
    .overview-progress__fill{display:block;height:100%;border-radius:inherit;background-color:var(--status-done-border);transition:width .35s ease}
    .overview-progress__note{color:var(--text-secondary);font-size:.74rem;line-height:1.35}

    @media (min-width:981px){
        .overview-chip--desktop{display:inline-flex}
        .overview-card--centered{align-items:center;justify-content:center}
        .overview-card--centered .overview-card__body{align-items:flex-start;justify-content:flex-start;text-align:left;width:fit-content;max-width:100%}
        .overview-card--centered .overview-copy{margin-inline:0}
        .overview-card--centered .overview-chips{justify-content:flex-start}
        .overview-card--centered .overview-progress{align-self:stretch;align-items:stretch;width:100%;max-width:none}
        .overview-card--centered .overview-progress__head{width:100%}
        .overview-card--centered .overview-progress__note{text-align:left}
    }
</style>

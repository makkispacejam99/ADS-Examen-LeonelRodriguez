<script setup>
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
</script>

<template>
    <article class="surface-card overview-card">
        <div class="overview-card__body">
            <h2>Hola, <span class="font-italic-accent">{{ props.user.name }}</span></h2>
            <p class="overview-copy">{{ props.meta.subtitle }}</p>

            <div class="overview-chips">
                <span class="overview-chip overview-chip--gold">
                    {{ props.stats.appointmentsCount }} citas
                </span>
                <span class="overview-chip overview-chip--sand">
                    {{ props.stats.inProgressCount }} en atención
                </span>
            </div>
        </div>
    </article>
</template>

<style scoped>
    .overview-card {
        position: relative;
        display: flex;
        align-items: center;
        overflow: hidden;
        padding: 1.2rem 1.4rem;
    }

    .overview-card__body {
        position: relative;
        z-index: 1;
        display: flex;
        flex-direction: column;
        gap: 0.45rem;
        min-width: 0;
    }

    .overview-card h2 {
        font-size: clamp(1.35rem, 2.1vw, 1.75rem);
        line-height: 1.15;
    }

    .overview-copy {
        max-width: 34ch;
        color: var(--text-secondary);
        font-size: 0.88rem;
        line-height: 1.45;
    }

    .overview-chips {
        display: flex;
        flex-wrap: wrap;
        gap: 0.45rem;
        margin-top: 0.15rem;
    }

    .overview-chip {
        padding: 0.28rem 0.7rem;
        border-radius: var(--radius-pill);
        color: var(--tone-ink);
        font-size: 0.76rem;
        font-weight: 700;
        white-space: nowrap;
    }

    .overview-chip--gold {
        background-color: var(--tone-gold);
    }

    .overview-chip--sand {
        background-color: var(--tone-sand);
    }
</style>

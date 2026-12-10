<script setup>
import { SECTION_META } from "../data/dashboard";
import SchedulesPanel from "./catalog/SchedulesPanel.vue";

const props = defineProps({
    user: {
        type: Object,
        required: true
    }
});

const meta = SECTION_META.horarios;
</script>

<template>
    <section class="catalog-workspace" aria-label="Mi horario">
        <header class="catalog-workspace__head">
            <div class="catalog-workspace__heading">
                <span class="catalog-workspace__kicker">Mi agenda</span>
                <h1>{{ meta.title }}</h1>
                <p class="catalog-workspace__subtitle">{{ meta.subtitle }}</p>
            </div>
        </header>

        <SchedulesPanel v-if="props.user.stylistId"
                        :can-manage="false"
                        :stylist-id="props.user.stylistId" />
        <p v-else class="catalog-state">
            Tu usuario todavía no está ligado a una estilista. Pedile al administrador que lo asocie.
        </p>
    </section>
</template>

<style scoped>
    .catalog-workspace__heading {
        min-width: 0;
    }

    .catalog-workspace__kicker {
        display: inline-flex;
        margin-bottom: 0.3rem;
        padding: 0.18rem 0.6rem;
        border-radius: var(--radius-pill);
        background-color: var(--tone-sand);
        color: var(--tone-ink);
        font-size: 0.74rem;
        font-weight: 700;
    }

    .catalog-workspace__heading h1 {
        font-size: clamp(1.5rem, 2.2vw, 1.9rem);
        line-height: 1.1;
    }

    .catalog-workspace__subtitle {
        margin-top: 0.2rem;
        color: var(--text-secondary);
        font-size: 0.85rem;
    }
</style>

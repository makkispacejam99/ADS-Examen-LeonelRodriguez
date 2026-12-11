<script setup>
import { computed, ref } from "vue";

const WEEKDAYS = ["L", "M", "M", "J", "V", "S", "D"];
const today = new Date();
const todayNumber = today.getDate();
const viewedDate = ref(new Date(today.getFullYear(), today.getMonth(), 1));

const isCurrentMonth = computed(() =>
    viewedDate.value.getFullYear() === today.getFullYear() &&
    viewedDate.value.getMonth() === today.getMonth());

const monthLabel = computed(() => {
    const label = new Intl.DateTimeFormat("es-HN", { month: "short", year: "numeric" }).format(viewedDate.value);
    return label.charAt(0).toUpperCase() + label.slice(1);
});

const todayLabel = computed(() => {
    const label = new Intl.DateTimeFormat("es-HN", {
        weekday: "long",
        day: "numeric",
        month: "short"
    }).format(today);
    return label.charAt(0).toUpperCase() + label.slice(1);
});

const cells = computed(() => {
    const year = viewedDate.value.getFullYear();
    const month = viewedDate.value.getMonth();
    const offset = (new Date(year, month, 1).getDay() + 6) % 7;
    const daysInMonth = new Date(year, month + 1, 0).getDate();
    const list = Array.from({ length: offset }, (_, index) => ({
        key: `pad-${index}`,
        day: ""
    }));

    for (let day = 1; day <= daysInMonth; day += 1) {
        list.push({
            key: `day-${day}`,
            day,
            isToday: isCurrentMonth.value && day === todayNumber
        });
    }

    return list;
});

function stepMonth(delta) {
    viewedDate.value = new Date(
        viewedDate.value.getFullYear(),
        viewedDate.value.getMonth() + delta,
        1
    );
}

function goToday() {
    viewedDate.value = new Date(today.getFullYear(), today.getMonth(), 1);
}
</script>

<template>
    <article class="surface-card calendar-card">
        <header class="calendar-card__head">
            <div class="calendar-card__heading">
                <span class="calendar-card__kicker">Hoy</span>
                <strong class="calendar-card__day">{{ todayLabel }}</strong>
            </div>
            <div class="calendar-card__nav">
                <button type="button"
                        class="calendar-card__arrow"
                        aria-label="Mes anterior"
                        @click="stepMonth(-1)">
                    <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m14.5 5-6 7 6 7" /></svg>
                </button>
                <span class="calendar-card__month">{{ monthLabel }}</span>
                <button type="button"
                        class="calendar-card__arrow"
                        aria-label="Mes siguiente"
                        @click="stepMonth(1)">
                    <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m9.5 5 6 7-6 7" /></svg>
                </button>
                <button type="button"
                        class="calendar-card__today"
                        :disabled="isCurrentMonth"
                        @click="goToday">
                    Hoy
                </button>
            </div>
        </header>

        <div class="calendar-grid" role="img" :aria-label="`Calendario de ${monthLabel}`">
            <span v-for="(label, index) in WEEKDAYS"
                  :key="`weekday-${index}`"
                  class="calendar-weekday">
                {{ label }}
            </span>
            <span v-for="cell in cells"
                  :key="cell.key"
                  :class="['calendar-day', { 'calendar-day--today': cell.isToday }]">
                {{ cell.day }}
            </span>
        </div>
    </article>
</template>

<style scoped>
    .calendar-card{display:flex;flex-direction:column;gap:.75rem;min-width:0;padding:1rem 1.15rem}
    .calendar-card__head{display:flex;flex-wrap:wrap;align-items:center;justify-content:space-between;gap:.4rem .6rem}
    .calendar-card__heading{display:flex;align-items:center;gap:.5rem;min-width:0}
    .calendar-card__kicker{padding:.16rem .55rem;border-radius:var(--radius-pill);background-color:var(--nav-active-bg);color:var(--nav-active-text);font-size:.7rem;font-weight:700}
    .calendar-card__day{overflow:hidden;font-family:var(--font-display);font-size:.95rem;line-height:1.2;text-overflow:ellipsis;white-space:nowrap}
    .calendar-card__nav{display:flex;align-items:center;gap:.35rem;margin-left:auto}
    .calendar-card__month{color:var(--text-secondary);font-size:.76rem;font-weight:700;white-space:nowrap}
    .calendar-card__arrow{display:inline-flex;align-items:center;justify-content:center;width:26px;height:26px;padding:0;border:1px solid var(--border-subtle);border-radius:var(--radius-pill);background-color:transparent;color:var(--text-primary);cursor:pointer;transition:background-color .16s ease,color .16s ease,border-color .16s ease}
    .calendar-card__arrow:hover{background-color:var(--accent-primary);border-color:transparent;color:var(--on-accent)}
    .calendar-card__today{padding:.22rem .65rem;border:1px solid var(--border-subtle);border-radius:var(--radius-pill);background-color:transparent;color:var(--text-primary);font-family:var(--font-sans);font-size:.72rem;font-weight:700;cursor:pointer;transition:background-color .16s ease,color .16s ease,border-color .16s ease,opacity .16s ease}
    .calendar-card__today:hover:not(:disabled){background-color:var(--accent-primary);border-color:transparent;color:var(--on-accent)}
    .calendar-card__today:disabled{opacity:.45;cursor:not-allowed}
    .calendar-grid{display:grid;flex:1;grid-template-columns:repeat(7,minmax(0,1fr));grid-auto-rows:minmax(20px,1fr);gap:.18rem}
    .calendar-weekday{display:flex;align-items:center;justify-content:center;color:var(--text-secondary);font-size:.68rem;font-weight:700}
    .calendar-day{display:flex;align-items:center;justify-content:center;border-radius:var(--radius-pill);color:var(--text-primary);font-size:.78rem;font-weight:600;font-variant-numeric:tabular-nums}
    .calendar-day--today{background-color:var(--nav-active-bg);color:var(--nav-active-text);font-weight:700}

    @media (max-width:640px){
        .calendar-card{gap:.5rem;padding:.75rem .85rem}
        .calendar-card__day{font-size:.88rem}
        .calendar-card__arrow{width:24px;height:24px}
        .calendar-card__today{padding:.18rem .55rem;font-size:.68rem}
        .calendar-grid{gap:.1rem;grid-auto-rows:minmax(16px,1fr)}
        .calendar-day{font-size:.72rem}
    }
</style>

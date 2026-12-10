<script setup>
import { computed } from "vue";
import { currencyFormatter } from "../../services/reportService";

const props = defineProps({
    paymentMethods: {
        type: Array,
        required: true
    },
    topServices: {
        type: Array,
        required: true
    },
    leastServices: {
        type: Array,
        required: true
    },
    appointmentsTotal: {
        type: Number,
        required: true
    },
    completedAppointments: {
        type: Number,
        required: true
    },
    cancelledAppointments: {
        type: Number,
        required: true
    }
});

const METHOD_COLORS = {
    Efectivo: "var(--palette-gold)",
    Tarjeta: "var(--palette-taupe)",
    Transferencia: "var(--palette-sand)"
};

const paymentTotal = computed(() =>
    props.paymentMethods.reduce((sum, method) => sum + Number(method.totalAmount || 0), 0)
);

const paymentSlices = computed(() => {
    const total = paymentTotal.value;
    let accumulated = 0;

    return props.paymentMethods.map((method) => {
        const amount = Number(method.totalAmount || 0);
        const percent = total > 0 ? (amount / total) * 100 : 0;
        const portion = total > 0 ? amount / total : 1 / Math.max(props.paymentMethods.length, 1);
        const start = accumulated;
        const end = accumulated + portion;
        accumulated = end;

        return {
            ...method,
            amount,
            percent,
            start,
            end,
            color: METHOD_COLORS[method.paymentMethod] || "var(--palette-taupe)"
        };
    });
});

const donutSegments = computed(() =>
    paymentSlices.value
        .filter((slice) => slice.percent > 0)
        .map((slice) => `${slice.color} ${(slice.start * 100).toFixed(2)}% ${(slice.end * 100).toFixed(2)}%`)
        .join(", ")
);

const maxServiceQuantity = computed(() =>
    Math.max(...props.topServices.map((service) => Number(service.quantity || 0)), 1)
);

const serviceQuantities = computed(() =>
    [...props.topServices, ...props.leastServices].map((service) => Number(service.quantity || 0))
);

const sharedServiceNames = computed(() => {
    const topNames = new Set(props.topServices.map((service) => service.serviceName));
    return props.leastServices.filter((service) => topNames.has(service.serviceName));
});

const completionPercent = computed(() => {
    if (props.appointmentsTotal <= 0) {
        return 0;
    }

    return Math.round((props.completedAppointments / props.appointmentsTotal) * 100);
});

const cancellationPercent = computed(() => {
    if (props.appointmentsTotal <= 0) {
        return 0;
    }

    return Math.round((props.cancelledAppointments / props.appointmentsTotal) * 100);
});

function serviceBarWidth(quantity) {
    return `${Math.max((Number(quantity || 0) / maxServiceQuantity.value) * 100, 0)}%`;
}
</script>

<template>
    <div class="report-charts">
        <article class="surface-card reports-card">
            <h4>Ventas por método (% del ingreso)</h4>
            <div v-if="paymentTotal > 0" class="donut-wrap">
                <div class="donut-chart"
                     role="img"
                     :style="{ background: `conic-gradient(${donutSegments})` }"
                     :aria-label="`Métodos de pago: ${paymentSlices.map((s) => `${s.paymentMethod} ${Math.round(s.percent)} por ciento`).join(', ')}`">
                    <div class="donut-hole">
                        <strong>{{ currencyFormatter.format(paymentTotal) }}</strong>
                        <span>ingresos</span>
                    </div>
                </div>
                <ul class="donut-legend">
                    <li v-for="slice in paymentSlices" :key="slice.paymentMethod">
                        <span class="legend-dot" :style="{ backgroundColor: slice.color }"></span>
                        <span class="legend-name">{{ slice.paymentMethod }}</span>
                        <span class="legend-value">{{ Math.round(slice.percent) }} %</span>
                    </li>
                </ul>
            </div>
            <p v-else class="reports-empty">Sin ingresos en el período.</p>
        </article>

        <article class="surface-card reports-card">
            <h4>Citas del período</h4>
            <div class="completion-chart">
                <div class="completion-ring"
                     role="img"
                     :style="{ background: `conic-gradient(var(--palette-gold) ${completionPercent}%, var(--metric-progress-track) 0)` }"
                     :aria-label="`${completionPercent} por ciento de citas completadas`">
                    <div class="completion-hole">
                        <strong>{{ completionPercent }}%</strong>
                        <span>completadas</span>
                    </div>
                </div>
                <ul class="completion-list">
                    <li>
                        <span class="legend-dot legend-dot--done"></span>
                        <span>Completadas</span>
                        <strong>{{ completedAppointments }}</strong>
                    </li>
                    <li>
                        <span class="legend-dot legend-dot--cancelled"></span>
                        <span>Canceladas</span>
                        <strong>{{ cancelledAppointments }}</strong>
                    </li>
                    <li class="completion-total">
                        <span>Total de citas</span>
                        <strong>{{ appointmentsTotal }}</strong>
                    </li>
                </ul>
            </div>
            <p class="completion-note">{{ cancellationPercent }}% de cancelación en el período.</p>
        </article>

        <article class="surface-card reports-card">
            <h4>Top servicios</h4>
            <div v-if="topServices.length" class="service-groups">
                <div class="service-group">
                    <h5>Más vendidos</h5>
                    <div class="service-bars">
                        <div v-for="(service, index) in topServices" :key="service.serviceName" class="service-bar">
                            <div class="service-bar__head">
                                <span>{{ index + 1 }}. {{ service.serviceName }}</span>
                                <span>{{ service.quantity }}</span>
                            </div>
                            <div class="service-bar__track">
                                <span class="service-bar__fill" :style="{ width: serviceBarWidth(service.quantity) }"></span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="service-group">
                    <h5>Menos vendidos</h5>
                    <div v-if="leastServices.length && !sharedServiceNames.length" class="service-bars">
                        <div v-for="(service, index) in leastServices" :key="service.serviceName" class="service-bar">
                            <div class="service-bar__head">
                                <span>{{ index + 1 }}. {{ service.serviceName }}</span>
                                <span>{{ service.quantity }}</span>
                            </div>
                            <div class="service-bar__track">
                                <span class="service-bar__fill service-bar__fill--least" :style="{ width: serviceBarWidth(service.quantity) }"></span>
                            </div>
                        </div>
                    </div>
                    <p v-else class="service-note">Solo hay un servicio vendido. Agrega otro para ver los menos vendidos.</p>
                </div>
            </div>
            <p v-else class="reports-empty">Sin servicios vendidos en el período.</p>
        </article>
    </div>


</template>

<style scoped>
    .report-charts {
        display: grid;
        grid-template-columns: repeat(3, minmax(0, 1fr));
        gap: 0.8rem;
    }

    .donut-wrap,
    .completion-chart {
        display: flex;
        align-items: center;
        gap: 1rem;
    }

    .donut-chart,
    .completion-ring {
        position: relative;
        flex-shrink: 0;
        width: 118px;
        height: 118px;
        border-radius: 50%;
    }

    .donut-hole,
    .completion-hole {
        position: absolute;
        inset: 16px;
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        gap: 0.1rem;
        border-radius: 50%;
        background-color: var(--surface-card);
        color: var(--text-primary);
        text-align: center;
    }

    .donut-hole strong,
    .completion-hole strong {
        font-family: var(--font-display);
        font-style: italic;
        font-size: 0.95rem;
        line-height: 1.1;
    }

    .donut-hole span,
    .completion-hole span {
        color: var(--text-secondary);
        font-size: 0.68rem;
        line-height: 1.2;
    }

    .donut-legend,
    .completion-list {
        display: flex;
        flex-direction: column;
        gap: 0.45rem;
        flex: 1;
        min-width: 0;
        margin: 0;
        padding: 0;
        list-style: none;
        font-size: 0.82rem;
        color: var(--text-primary);
    }

    .donut-legend li,
    .completion-list li {
        display: flex;
        align-items: center;
        gap: 0.5rem;
    }

    .legend-dot {
        flex-shrink: 0;
        width: 10px;
        height: 10px;
        border-radius: 50%;
    }

    .legend-dot--done {
        background-color: var(--palette-gold);
    }

    .legend-dot--cancelled {
        background-color: var(--palette-taupe);
    }

    .legend-name {
        flex: 1;
        min-width: 0;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    .legend-value {
        color: var(--text-secondary);
        font-weight: 700;
        white-space: nowrap;
    }

    .completion-list li strong {
        margin-left: auto;
    }

    .completion-total {
        padding-top: 0.45rem;
        border-top: 1px solid var(--border-subtle);
        color: var(--text-secondary);
    }

    .completion-note {
        margin: 0.6rem 0 0;
        color: var(--text-secondary);
        font-size: 0.76rem;
    }

    .service-groups {
        display: flex;
        flex-direction: column;
        gap: 0.9rem;
    }

    .service-group h5 {
        margin: 0 0 0.45rem;
        color: var(--text-secondary);
        font-size: 0.72rem;
        font-weight: 700;
        letter-spacing: 0.05em;
        text-transform: uppercase;
    }

    .service-bars {
        display: flex;
        flex-direction: column;
        gap: 0.55rem;
    }

    .service-note {
        margin: 0;
        color: var(--text-secondary);
        font-size: 0.74rem;
        line-height: 1.35;
    }

    .service-bar__head {
        display: flex;
        justify-content: space-between;
        gap: 0.6rem;
        margin-bottom: 0.25rem;
        font-size: 0.8rem;
        color: var(--text-primary);
    }

    .service-bar__head span:first-child {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    .service-bar__track {
        height: 8px;
        overflow: hidden;
        border-radius: var(--radius-pill);
        background-color: var(--metric-progress-track);
    }

    .service-bar__fill {
        display: block;
        height: 100%;
        border-radius: inherit;
        background-color: var(--palette-gold);
    }

    .service-bar__fill--least {
        background-color: var(--palette-taupe);
    }

    @media (max-width: 1000px) {
        .report-charts {
            grid-template-columns: 1fr;
        }
    }

    .report-charts > article {
        min-width: 0;
        overflow: hidden;
    }

    @media print {
        .report-charts {
            grid-template-columns: repeat(2, minmax(0, 1fr));
            break-inside: avoid;
        }

        .report-charts > article:last-child {
            grid-column: 1 / -1;
        }

        .donut-wrap,
        .completion-chart {
            flex-direction: column;
            align-items: stretch;
            gap: 0.6rem;
            text-align: center;
        }

        .donut-chart,
        .completion-ring {
            align-self: center;
            width: 96px;
            height: 96px;
        }

        .donut-hole,
        .completion-hole {
            inset: 13px;
        }

        .donut-hole strong,
        .completion-hole strong {
            font-size: 0.8rem;
            overflow-wrap: anywhere;
        }

        .donut-legend,
        .completion-list {
            flex: none;
            width: 100%;
            text-align: left;
        }

        .completion-note {
            text-align: center;
        }

        .donut-chart,
        .completion-ring,
        .donut-hole,
        .completion-hole,
        .service-bar__fill,
        .legend-dot,
        .service-bar__fill--least {
            force-color-adjust: none;
        }
    }
</style>

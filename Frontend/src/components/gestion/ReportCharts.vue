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
            <p v-else class="reports-empty reports-empty--block">Sin ingresos en el período.</p>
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
            <p v-else class="reports-empty reports-empty--block">Sin servicios vendidos en el período.</p>
        </article>
    </div>


</template>


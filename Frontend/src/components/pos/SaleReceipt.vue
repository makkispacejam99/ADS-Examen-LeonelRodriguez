<script setup>
import { computed } from "vue";
import { formatTime12h } from "../../data/time";
import ModalShell from "../ui/ModalShell.vue";

const props = defineProps({
    sale: { type: Object, required: true },
    stylistName: { type: String, default: "" }
});

const emit = defineEmits(["close", "new-sale", "after-print"]);

const currency = new Intl.NumberFormat("es-HN", {
    style: "currency",
    currency: "HNL",
    minimumFractionDigits: 2
});

const dateLabel = computed(() => {
    const date = new Intl.DateTimeFormat("es-HN", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric"
    }).format(new Date(props.sale.createdAt));

    return `${date} · ${formatTime12h(props.sale.createdAt)}`;
});

const numberLabel = computed(() => `FAC-${String(props.sale.id).padStart(6, "0")}`);

function printReceipt() {
    window.print();
    emit("after-print");
}
</script>

<template>
    <ModalShell title="Comprobante de compra" subtitle="Factura emitida. Podés imprimirla o guardar la venta." wide @close="emit('close')">
        <div class="receipt">
            <div class="receipt__head">
                <div>
                    <p class="receipt__brand">SalonPOS</p>
                    <p class="receipt__title">Comprobante de compra</p>
                </div>
                <p class="receipt__number">{{ numberLabel }}</p>
            </div>

            <dl class="receipt__meta">
                <div><dt>Fecha</dt><dd>{{ dateLabel }}</dd></div>
                <div v-if="sale.status === 'Anulada'"><dt>Estado</dt><dd>ANULADA</dd></div>
                <div><dt>Cliente</dt><dd>{{ sale.clientName || "-" }}</dd></div>
                <div v-if="stylistName"><dt>Estilista</dt><dd>{{ stylistName }}</dd></div>
                <div v-if="sale.createdByName"><dt>Cobrado por</dt><dd>{{ sale.createdByName }}</dd></div>
                <div v-if="sale.appointmentId"><dt>Origen</dt><dd>Cita #{{ sale.appointmentId }}</dd></div>
                <div v-else><dt>Origen</dt><dd>Venta directa</dd></div>
            </dl>

            <table class="receipt__table">
                <thead>
                    <tr>
                        <th>Detalle</th>
                        <th>Cant.</th>
                        <th>Precio</th>
                        <th>Subtotal</th>
                    </tr>
                </thead>
                <tbody>
                    <tr v-for="line in sale.details" :key="line.id">
                        <td>{{ line.itemName }} <span class="receipt__type">{{ line.itemType }}</span></td>
                        <td>{{ line.quantity }}</td>
                        <td>{{ currency.format(line.unitPrice) }}</td>
                        <td>{{ currency.format(line.subtotal) }}</td>
                    </tr>
                </tbody>
            </table>

            <dl class="receipt__totals">
                <div><dt>Subtotal</dt><dd>{{ currency.format(sale.subtotalAmount) }}</dd></div>
                <div><dt>ISV (15 %)</dt><dd>{{ currency.format(sale.taxAmount) }}</dd></div>
                <div class="receipt__grand"><dt>Total</dt><dd>{{ currency.format(sale.totalAmount) }}</dd></div>
            </dl>

            <dl class="receipt__meta receipt__meta--pay">
                <div><dt>Método</dt><dd>{{ sale.paymentMethod }}</dd></div>
                <div v-if="sale.paymentReference"><dt>Referencia</dt><dd>{{ sale.paymentReference }}</dd></div>
                <div><dt>Recibido</dt><dd>{{ currency.format(sale.amountReceived) }}</dd></div>
                <div v-if="sale.changeAmount"><dt>Cambio</dt><dd>{{ currency.format(sale.changeAmount) }}</dd></div>
            </dl>

            <p class="receipt__foot">Gracias por su compra. Conserve este comprobante.</p>
        </div>

        <template #footer>
            <button v-if="sale.status !== 'Anulada'" type="button" class="pill-btn pill-btn--ghost" @click="emit('new-sale')">Venta nueva</button>
            <button v-else type="button" class="pill-btn pill-btn--ghost" @click="emit('close')">Cerrar</button>
            <button type="button" class="pill-btn pill-btn--primary" @click="printReceipt">
                <span class="material-symbols-rounded" aria-hidden="true">print</span>
                Imprimir
            </button>
        </template>
    </ModalShell>
</template>

<style scoped>
    .receipt {
        padding: 1.4rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-card);
        background:
            radial-gradient(circle at 100% 0%, color-mix(in srgb, var(--palette-gold) 32%, transparent), transparent 55%),
            linear-gradient(180deg, var(--palette-white), color-mix(in srgb, var(--palette-cream) 55%, var(--palette-white)));
        color: var(--palette-ink);
        box-shadow: 0 10px 26px color-mix(in srgb, var(--palette-ink) 8%, transparent);
    }

    .receipt__head {
        display: flex;
        align-items: flex-start;
        justify-content: space-between;
        gap: 1rem;
        padding-bottom: 0.9rem;
        border-bottom: 2px solid var(--palette-gold);
    }

    .receipt__brand {
        font-family: var(--font-display);
        font-style: italic;
        font-size: 1.6rem;
        font-weight: 700;
        line-height: 1.1;
        letter-spacing: -0.02em;
        color: var(--palette-ink);
    }

    .receipt__title {
        margin-top: 0.2rem;
        font-size: 0.78rem;
        font-weight: 700;
        letter-spacing: 0.12em;
        text-transform: uppercase;
        color: color-mix(in srgb, var(--palette-ink) 66%, var(--palette-taupe));
    }

    .receipt__number {
        font-family: var(--font-display);
        font-style: italic;
        font-size: 1.1rem;
        font-weight: 700;
        white-space: nowrap;
        padding: 0.3rem 0.7rem;
        border: 1px solid var(--glass-border);
        border-radius: var(--radius-pill);
        background-color: color-mix(in srgb, var(--palette-gold) 38%, var(--palette-white));
        color: var(--palette-ink);
    }

    .receipt__meta {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 0.35rem 1rem;
        margin: 0.8rem 0 0;
        font-size: 0.84rem;
    }

    .receipt__meta div {
        display: flex;
        gap: 0.4rem;
        min-width: 0;
    }

    .receipt__meta dt {
        color: color-mix(in srgb, var(--palette-ink) 66%, var(--palette-taupe));
        font-weight: 600;
        white-space: nowrap;
    }

    .receipt__meta dd {
        margin: 0;
        font-weight: 600;
        overflow-wrap: anywhere;
    }

    .receipt__table {
        width: 100%;
        margin-top: 0.9rem;
        border-collapse: collapse;
        font-size: 0.84rem;
    }

    .receipt__table th {
        padding: 0.55rem 0.4rem;
        background-color: color-mix(in srgb, var(--palette-sand) 70%, var(--palette-white));
        color: color-mix(in srgb, var(--palette-ink) 74%, var(--palette-taupe));
        font-size: 0.7rem;
        font-weight: 700;
        letter-spacing: 0.05em;
        text-transform: uppercase;
        border-bottom: 1px solid var(--palette-taupe);
    }

    .receipt__table th,
    .receipt__table td {
        padding: 0.45rem 0.4rem;
        border-bottom: 1px solid var(--border-subtle);
        text-align: left;
        vertical-align: top;
    }

    .receipt__table th:not(:first-child),
    .receipt__table td:not(:first-child) {
        text-align: right;
        white-space: nowrap;
    }

    .receipt__type {
        display: inline-block;
        margin-left: 0.35rem;
        padding: 0.08rem 0.45rem;
        border-radius: var(--radius-pill);
        background-color: var(--palette-sand);
        color: color-mix(in srgb, var(--palette-ink) 74%, var(--palette-taupe));
        font-size: 0.66rem;
        font-weight: 700;
        text-transform: uppercase;
        letter-spacing: 0.04em;
    }

    .receipt__totals {
        display: flex;
        flex-direction: column;
        gap: 0.2rem;
        align-items: flex-end;
        margin: 0.8rem 0 0;
        font-size: 0.86rem;
    }

    .receipt__totals div {
        display: flex;
        gap: 2rem;
    }

    .receipt__totals dt {
        color: color-mix(in srgb, var(--palette-ink) 66%, var(--palette-taupe));
    }

    .receipt__totals dd {
        margin: 0;
        font-variant-numeric: tabular-nums;
    }

    .receipt__grand {
        padding-top: 0.25rem;
        border-top: 1px solid var(--palette-gold);
        font-size: 1.1rem;
        font-weight: 700;
    }

    .receipt__meta--pay {
        margin-top: 0.9rem;
        padding-top: 0.7rem;
        border-top: 1px dashed var(--border-subtle);
    }

    .receipt__foot {
        margin-top: 0.9rem;
        text-align: center;
        font-size: 0.78rem;
        font-style: italic;
        color: color-mix(in srgb, var(--palette-ink) 66%, var(--palette-taupe));
    }

    @media print {
        .receipt {
            border: 1px solid var(--palette-taupe);
            border-radius: var(--radius-card);
            padding: 1.2rem;
            background: var(--palette-white);
            color: var(--palette-ink);
            box-shadow: none;
        }

        .receipt * {
            box-shadow: none;
            text-shadow: none;
        }

        .receipt__brand {
            color: var(--palette-ink);
        }

        .receipt__title {
            color: color-mix(in srgb, var(--palette-ink) 66%, var(--palette-taupe));
        }

        .receipt__number {
            border: 1px solid var(--palette-taupe);
            background-color: color-mix(in srgb, var(--palette-gold) 38%, var(--palette-white));
            color: var(--palette-ink);
        }

        .receipt__meta dt,
        .receipt__totals dt,
        .receipt__foot {
            color: color-mix(in srgb, var(--palette-ink) 66%, var(--palette-taupe));
        }

        .receipt__table th {
            background-color: color-mix(in srgb, var(--palette-sand) 70%, var(--palette-white));
            color: color-mix(in srgb, var(--palette-ink) 74%, var(--palette-taupe));
            border-bottom: 1px solid var(--palette-taupe);
        }

        .receipt__table td {
            border-bottom: 1px solid color-mix(in srgb, var(--palette-taupe) 45%, transparent);
        }

        .receipt__type {
            background-color: var(--palette-sand);
            color: color-mix(in srgb, var(--palette-ink) 74%, var(--palette-taupe));
        }

        .receipt__grand {
            border-top: 1px solid var(--palette-gold);
        }

        .receipt__head {
            border-bottom: 2px solid var(--palette-gold);
        }

        .receipt__meta--pay {
            border-top: 1px dashed var(--palette-taupe);
        }
    }

    @media (max-width: 560px) {
        .receipt__meta {
            grid-template-columns: 1fr;
        }
    }
</style>

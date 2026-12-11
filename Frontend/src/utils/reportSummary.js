import { currencyFormatter, formatDateLabel } from "../services/reportService";

export const PAYMENT_OPTIONS = [
    { value: "", label: "Todos los métodos" },
    { value: "Efectivo", label: "Efectivo" },
    { value: "Tarjeta", label: "Tarjeta" },
    { value: "Transferencia", label: "Transferencia" }
];

function percentOf(part, total) {
    return total > 0 ? Math.round((part / total) * 100) : 0;
}

export function completionPercentOf(report) {
    return report ? percentOf(report.completedAppointments, report.appointmentsCount) : 0;
}

export function cancelledPercentOf(report) {
    return report ? percentOf(report.cancelledAppointments, report.appointmentsCount) : 0;
}

export function voidedPercentOf(report) {
    if (!report) {
        return 0;
    }

    return percentOf(report.voidedSalesCount, report.salesCount + report.voidedSalesCount);
}

export function voidedAmountOf(report) {
    return (report?.voidedSales || []).reduce((sum, sale) => sum + Number(sale.totalAmount || 0), 0);
}

export function personLabel(name, role) {
    if (!name) {
        return "-";
    }

    return role ? `${name} (${role})` : name;
}

export function periodLabelOf(report) {
    if (!report) {
        return "";
    }

    return `${formatDateLabel(report.fromDate)} a ${formatDateLabel(report.toDate)}`;
}

export function buildReportMetrics(report) {
    if (!report) {
        return [];
    }

    const completion = completionPercentOf(report);
    const cancelled = cancelledPercentOf(report);
    const voided = voidedPercentOf(report);

    return [
        {
            id: "citas-canceladas",
            label: "Citas canceladas",
            value: String(report.cancelledAppointments),
            detail: `${cancelled}% de las citas · ${report.completedAppointments} completadas (${completion}%)`,
            icon: "event_busy",
            tone: "clay"
        },
        {
            id: "facturas-anuladas",
            label: "Facturas anuladas",
            value: String(report.voidedSalesCount),
            detail: `${voided}% de las facturas · ${currencyFormatter.format(voidedAmountOf(report))} anulado`,
            icon: "receipt_long",
            tone: "sand"
        },
        {
            id: "citas",
            label: "Citas del período",
            value: String(report.appointmentsCount),
            detail: `${report.completedAppointments} completadas (${completion}%) · ${report.cancelledAppointments} canceladas`,
            icon: "calendar_month",
            tone: "gold"
        }
    ];
}

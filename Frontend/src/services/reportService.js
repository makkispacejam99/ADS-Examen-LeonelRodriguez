import { apiRequest } from "./apiClient";

export function getReportSummary({ fromDate, toDate, paymentMethod, stylistId } = {}) {
    return apiRequest("/api/Reports/summary", {
        query: { fromDate, toDate, paymentMethod, stylistId }
    });
}

export function getCancelledAppointmentsAudit({ fromDate, toDate, stylistId, reason, search } = {}) {
    return apiRequest("/api/Reports/cancelled-appointments", {
        query: { fromDate, toDate, stylistId, reason, search }
    });
}

export const currencyFormatter = new Intl.NumberFormat("es-HN", {
    style: "currency",
    currency: "HNL",
    maximumFractionDigits: 2
});

export function formatDateLabel(value) {
    if (!value) {
        return "";
    }

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {
        return "";
    }

    return date.toLocaleDateString("es-HN", {
        day: "2-digit",
        month: "short",
        year: "numeric"
    });
}

export function formatDateTimeLabel(value) {
    if (!value) {
        return "";
    }

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {
        return "";
    }

    return `${date.toLocaleDateString("es-HN", {
        day: "2-digit",
        month: "short",
        year: "numeric"
    })} ${date.toLocaleTimeString("en-US", {
        hour: "numeric",
        minute: "2-digit",
        hour12: true
    }).toLowerCase()}`;
}

export function toIsoDate(date) {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return `${year}-${month}-${day}`;
}

export function currentMonthRange() {
    const today = new Date();
    const firstDay = new Date(today.getFullYear(), today.getMonth(), 1);
    return { fromDate: toIsoDate(firstDay), toDate: toIsoDate(today) };
}

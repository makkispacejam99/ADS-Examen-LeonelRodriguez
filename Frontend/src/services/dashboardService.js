import { apiRequest } from "./apiClient";

const STATUS_TONES = {
    "En proceso": "gold",
    Confirmada: "sand",
    Programada: "clay",
    Completada: "sand",
    Cancelada: "clay"
};

function toApiDate(date) {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return `${year}-${month}-${day}`;
}

function toTimeLabel(value) {
    const date = new Date(value);
    return `${String(date.getHours()).padStart(2, "0")}:${String(date.getMinutes()).padStart(2, "0")}`;
}

function buildTitle(appointment) {
    const names = appointment.details.map((detail) => detail.serviceName).filter(Boolean);
    return names.length ? names.join(", ") : `Cita #${appointment.id}`;
}

function toAgendaRow(appointment, isStylist) {
    return {
        id: appointment.id,
        time: toTimeLabel(appointment.appointmentDate),
        title: buildTitle(appointment),
        subtitle: isStylist ? appointment.clientName : appointment.stylistName,
        status: appointment.status,
        tone: STATUS_TONES[appointment.status] || "sand"
    };
}

function buildDailySummary(sales) {
    const issued = sales.filter((sale) => sale.status !== "Anulada");
    return {
        revenue: issued.reduce((total, sale) => total + sale.totalAmount, 0),
        salesCount: issued.length
    };
}

function findTopService(appointments) {
    const counters = new Map();

    appointments.forEach((appointment) => {
        appointment.details.forEach((detail) => {
            if (!detail.serviceName) {
                return;
            }
            const current = counters.get(detail.serviceName) || { name: detail.serviceName, count: 0 };
            current.count += detail.quantity;
            counters.set(detail.serviceName, current);
        });
    });

    return [...counters.values()].sort((a, b) => b.count - a.count)[0] || null;
}

async function loadAppointments(user, date) {
    if (user.role === "Estilista" && !user.stylistId) {
        return [];
    }

    return apiRequest("/api/Appointments", {
        query: {
            date,
            stylistId: user.role === "Estilista" ? user.stylistId : undefined
        }
    });
}

async function loadLowStock() {
    const products = await apiRequest("/api/Stock/products/low-stock");
    return products.map((product) => ({
        id: product.id,
        name: product.name,
        category: product.category,
        stock: product.currentStock,
        minimum: product.minimumStock
    }));
}

export async function loadDashboardData(user) {
    const today = new Date();
    const date = toApiDate(today);
    const isStylist = user.role === "Estilista";

    const appointments = await loadAppointments(user, date);

    const [sales, lowStockItems] = isStylist
        ? [[], []]
        : await Promise.all([
            apiRequest("/api/Billing/sales", { query: { fromDate: date, toDate: date } }),
            loadLowStock()
        ]);

    const summary = buildDailySummary(sales);
    const orderedRows = appointments
        .map((appointment) => toAgendaRow(appointment, isStylist))
        .sort((a, b) => a.time.localeCompare(b.time));

    const upcoming = orderedRows.find((row) => ["Programada", "Confirmada"].includes(row.status));

    return {
        rows: orderedRows,
        lowStockItems,
        stats: {
            appointmentsCount: appointments.length,
            inProgressCount: appointments.filter((appointment) => appointment.status === "En proceso").length,
            completedCount: appointments.filter((appointment) => appointment.status === "Completada").length,
            revenue: summary.revenue,
            salesCount: summary.salesCount,
            lowStockCount: lowStockItems.length,
            nextAppointment: upcoming || null,
            topService: isStylist ? null : findTopService(appointments)
        }
    };
}

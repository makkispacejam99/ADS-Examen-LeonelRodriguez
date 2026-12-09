export const SECTION_META = {
    dashboard: {
        title: "Resumen del salón",
        subtitle: "Vista general de actividad, caja y disponibilidad del equipo."
    },
    agenda: {
        title: "Agenda de citas",
        subtitle: "Control de turnos, horarios y seguimiento del día."
    },
    pos: {
        title: "Cobro en caja",
        subtitle: "Registro de servicios, pagos y cierre rápido."
    },
    catalogos: {
        title: "Catálogos e inventario",
        subtitle: "Servicios, estilistas y productos disponibles."
    }
};

export const QUICK_METRICS = [
    {
        id: "turnos",
        label: "Citas hoy",
        value: "18",
        detail: "4 en atención",
        icon: "event_available",
        variant: "accent",
        tone: "caramel",
        trend: "+12%"
    },
    {
        id: "caja",
        label: "Ingresos turno",
        value: "$4,820",
        detail: "Efectivo y tarjeta",
        icon: "payments",
        variant: "plain",
        tone: "sage",
        trend: "+8%"
    },
    {
        id: "stock",
        label: "Stock activo",
        value: "94%",
        detail: "2 reposiciones suaves",
        icon: "inventory_2",
        variant: "plain",
        tone: "clay",
        progress: 94
    }
];

export const WEEK_ACTIVITY = {
    labels: ["L", "M", "M", "J", "V", "S", "D"],
    values: [44, 62, 38, 74, 56, 92, 58],
    todayIndex: 5
};

export const RECENT_ACTIVITY = [
    {
        id: 1,
        title: "Keratina orgánica",
        area: "Agenda · Cabina 1",
        status: "En curso",
        tone: "caramel",
        icon: "spa",
        target: "agenda"
    },
    {
        id: 2,
        title: "Corte y peinado",
        area: "Cobro POS · Caja",
        status: "Listo para cobro",
        tone: "sage",
        icon: "content_cut",
        target: "pos"
    },
    {
        id: 3,
        title: "Tinte botánico",
        area: "Catálogos · Insumos",
        status: "Verificado",
        tone: "clay",
        icon: "science",
        target: "catalogos"
    }
];

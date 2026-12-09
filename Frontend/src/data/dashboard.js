export const SECTION_META = {
    dashboard: {
        title: "Resumen del salón",
        subtitle: "Tu agenda, caja y equipo de hoy."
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
        id: "servicio",
        label: "Servicio más pedido",
        value: "Keratina orgánica",
        detail: "12 servicios",
        icon: "auto_awesome",
        tone: "gold"
    },
    {
        id: "ingresos",
        label: "Ingresos de hoy",
        value: "$4,820",
        detail: "Efectivo y tarjeta",
        icon: "payments",
        tone: "sand",
        trend: "+8%"
    },
    {
        id: "stock",
        label: "Stock bajo",
        value: "4 insumos",
        detail: "Keratina, tinte +2",
        icon: "inventory_2",
        tone: "clay",
        action: "Ver insumos",
        level: 22
    }
];

export const LOW_STOCK_ITEMS = [
    {
        id: 1,
        name: "Keratina orgánica",
        category: "Tratamientos",
        stock: 2,
        minimum: 10
    },
    {
        id: 2,
        name: "Tinte botánico",
        category: "Color",
        stock: 3,
        minimum: 12
    },
    {
        id: 3,
        name: "Aceite de argán",
        category: "Cuidado",
        stock: 1,
        minimum: 8
    },
    {
        id: 4,
        name: "Fijador profesional",
        category: "Estilizado",
        stock: 2,
        minimum: 6
    }
];

export const AGENDA_PREVIEW = [
    {
        id: 1,
        time: "09:00",
        title: "Keratina orgánica",
        stylist: "Yesenia O.",
        status: "En curso",
        tone: "gold"
    },
    {
        id: 2,
        time: "10:30",
        title: "Corte y peinado",
        stylist: "Marcela R.",
        status: "Próxima",
        tone: "sand"
    },
    {
        id: 3,
        time: "12:00",
        title: "Tinte botánico",
        stylist: "Yesenia O.",
        status: "Confirmada",
        tone: "sand"
    },
    {
        id: 4,
        time: "14:30",
        title: "Manicure spa",
        stylist: "Lucía M.",
        status: "Pendiente",
        tone: "clay"
    }
];

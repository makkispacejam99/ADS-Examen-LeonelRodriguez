import ExcelJS from "exceljs";

const COLORS = {
    titleFill: { type: "pattern", pattern: "solid", fgColor: { argb: "FF1C1815" } },
    titleFont: { color: { argb: "FFF3EEE4" }, bold: true, size: 14 },
    metaFont: { size: 10, italic: true, color: { argb: "FF6B6257" } },
    headerFill: { type: "pattern", pattern: "solid", fgColor: { argb: "FFDCC8A8" } },
    headerFont: { bold: true, size: 10, color: { argb: "FF1C1815" } },
    sectionFill: { type: "pattern", pattern: "solid", fgColor: { argb: "FFE6DED0" } },
    sectionFont: { bold: true, size: 11, color: { argb: "FF1C1815" } },
    bodyFont: { size: 11, color: { argb: "FF1C1815" } },
    mutedFont: { size: 11, italic: true, color: { argb: "FF6B6257" } },
    totalFill: { type: "pattern", pattern: "solid", fgColor: { argb: "FFF3EEE4" } },
    totalFont: { bold: true, size: 11, color: { argb: "FF1C1815" } },
    thinBorder: {
        top: { style: "thin", color: { argb: "FFE0D6C2" } },
        left: { style: "thin", color: { argb: "FFE0D6C2" } },
        bottom: { style: "thin", color: { argb: "FFE0D6C2" } },
        right: { style: "thin", color: { argb: "FFE0D6C2" } }
    }
};

const MONEY_FORMAT = '"L." #,##0.00';
const DATE_FORMAT = 'dd/mm/yyyy';
const DATETIME_FORMAT = 'dd/mm/yyyy h:mm am/pm';

function setCell(sheet, rowNumber, column, value, style = {}) {
    const cell = sheet.getCell(rowNumber, column);
    cell.value = value;
    if (style.font) cell.font = style.font;
    if (style.fill) cell.fill = style.fill;
    if (style.alignment) cell.alignment = style.alignment;
    if (style.border) cell.border = style.border;
    if (style.numFmt) cell.numFmt = style.numFmt;
    return cell;
}

function mergeTitle(sheet, rowNumber, lastColumn, text) {
    sheet.mergeCells(rowNumber, 1, rowNumber, lastColumn);
    setCell(sheet, rowNumber, 1, text, {
        font: COLORS.titleFont,
        fill: COLORS.titleFill,
        alignment: { vertical: "middle" }
    });
    sheet.getRow(rowNumber).height = 26;
}

function setHeaderRow(sheet, rowNumber, headers, rightAligned = []) {
    headers.forEach((header, index) => {
        setCell(sheet, rowNumber, index + 1, header, {
            font: COLORS.headerFont,
            fill: COLORS.headerFill,
            border: COLORS.thinBorder,
            alignment: {
                vertical: "middle",
                horizontal: rightAligned.includes(index) ? "right" : "left"
            }
        });
    });
    sheet.getRow(rowNumber).height = 20;
}

function setDataRow(sheet, rowNumber, values, options = {}) {
    values.forEach((value, index) => {
        setCell(sheet, rowNumber, index + 1, value, {
            font: options.font || COLORS.bodyFont,
            fill: options.fill,
            border: COLORS.thinBorder,
            alignment: {
                vertical: "middle",
                horizontal: options.rightAligned?.includes(index) ? "right" : "left"
            },
            numFmt: options.numFmts?.[index]
        });
    });
    sheet.getRow(rowNumber).height = 19;
}

function setSectionRow(sheet, rowNumber, lastColumn, text) {
    sheet.mergeCells(rowNumber, 1, rowNumber, lastColumn);
    setCell(sheet, rowNumber, 1, text, {
        font: COLORS.sectionFont,
        fill: COLORS.sectionFill,
        alignment: { vertical: "middle" }
    });
    sheet.getRow(rowNumber).height = 22;
}

function setWidths(sheet, widths) {
    widths.forEach((width, index) => {
        sheet.getColumn(index + 1).width = width;
    });
}

function buildResumenSheet(workbook, report, periodText, stylistName) {
    const sheet = workbook.addWorksheet("Resumen");
    setWidths(sheet, [34, 16, 20]);
    sheet.pageSetup.fitToPage = true;
    sheet.pageSetup.orientation = "portrait";
    sheet.pageSetup.fitToWidth = 1;
    sheet.pageSetup.fitToHeight = 1;
    sheet.printTitleRows = "1:4";

    mergeTitle(sheet, 1, 3, "Reporte del salón");
    sheet.mergeCells(2, 1, 2, 3);
    setCell(sheet, 2, 1, `Período: ${periodText}`, { font: COLORS.metaFont });
    sheet.mergeCells(3, 1, 3, 3);
    setCell(sheet, 3, 1, `Método de pago: ${report.paymentMethod || "Todos"} · Estilista: ${stylistName}`, { font: COLORS.metaFont });

    let row = 5;
    setSectionRow(sheet, row, 3, "Resumen del período");
    row += 1;
    setHeaderRow(sheet, row, ["Concepto", "", "Monto"], [2]);
    row += 1;

    const summary = [
        ["Subtotal (antes de ISV)", report.subtotalAmount],
        ["ISV cobrado (15 %)", report.taxAmount],
        ["Total de ingresos", report.totalAmount]
    ];

    summary.forEach(([label, amount], index) => {
        const isTotal = index === summary.length - 1;
        setDataRow(sheet, row, [label, "", amount], {
            font: isTotal ? COLORS.totalFont : COLORS.bodyFont,
            fill: isTotal ? COLORS.totalFill : undefined,
            rightAligned: [2],
            numFmts: { 2: MONEY_FORMAT }
        });
        row += 1;
    });

    const counts = [
        ["Ventas registradas", report.salesCount],
        ["Ventas anuladas", report.voidedSalesCount],
        ["Monto anulado en facturas", report.voidedSales.reduce((sum, sale) => sum + Number(sale.totalAmount || 0), 0), MONEY_FORMAT],
        ["Citas del período", report.appointmentsCount],
        ["Citas completadas", report.completedAppointments],
        ["Citas canceladas", report.cancelledAppointments]
    ];

    counts.forEach(([label, amount, numFmt]) => {
        setDataRow(sheet, row, [label, "", amount], { rightAligned: [2], numFmts: numFmt ? { 2: numFmt } : undefined });
        row += 1;
    });

    row += 1;
    setSectionRow(sheet, row, 3, "Ventas por método de pago");
    row += 1;
    setHeaderRow(sheet, row, ["Método de pago", "Ventas", "Total"], [1, 2]);
    row += 1;

    if (report.paymentMethods.length) {
        report.paymentMethods.forEach((item) => {
            setDataRow(sheet, row, [item.paymentMethod, item.salesCount, item.totalAmount], {
                rightAligned: [1, 2],
                numFmts: { 2: MONEY_FORMAT }
            });
            row += 1;
        });
    } else {
        sheet.mergeCells(row, 1, row, 3);
        setCell(sheet, row, 1, "Sin ventas en el período.", { font: COLORS.mutedFont, alignment: { horizontal: "center" } });
        row += 1;
    }

    row += 1;
    setSectionRow(sheet, row, 3, "Top servicios más vendidos");
    row += 1;
    setHeaderRow(sheet, row, ["Servicio", "Cantidad", "Total"], [1, 2]);
    row += 1;

    if (report.topServices.length) {
        report.topServices.forEach((item) => {
            setDataRow(sheet, row, [item.serviceName, item.quantity, item.totalAmount], {
                rightAligned: [1, 2],
                numFmts: { 2: MONEY_FORMAT }
            });
            row += 1;
        });
    } else {
        sheet.mergeCells(row, 1, row, 3);
        setCell(sheet, row, 1, "Sin servicios vendidos en el período.", { font: COLORS.mutedFont, alignment: { horizontal: "center" } });
        row += 1;
    }

    row += 1;
    setSectionRow(sheet, row, 3, "Top servicios menos vendidos");
    row += 1;
    setHeaderRow(sheet, row, ["Servicio", "Cantidad", "Total"], [1, 2]);
    row += 1;

    if (report.leastServices.length && report.leastServices.some((item) => !report.topServices.some((top) => top.serviceName === item.serviceName))) {
        report.leastServices.forEach((item) => {
            setDataRow(sheet, row, [item.serviceName, item.quantity, item.totalAmount], {
                rightAligned: [1, 2],
                numFmts: { 2: MONEY_FORMAT }
            });
            row += 1;
        });
    } else {
        sheet.mergeCells(row, 1, row, 3);
        setCell(sheet, row, 1, report.topServices.length ? "Solo hay un servicio vendido. Agrega otro para ver los menos vendidos." : "Sin servicios vendidos en el período.", { font: COLORS.mutedFont, alignment: { horizontal: "center" } });
        row += 1;
    }

    row += 1;
    setSectionRow(sheet, row, 3, "Cancelaciones del período");
    row += 1;
    sheet.mergeCells(row, 1, row, 3);
    setCell(sheet, row, 1, `Citas canceladas: ${report.cancelledAppointments} · Facturas anuladas: ${report.voidedSalesCount}`, { font: COLORS.mutedFont });
    row += 1;
}

function billedByLabelSale(sale) {
    if (sale.createdByName) {
        return sale.createdByRole ? `${sale.createdByName} (${sale.createdByRole})` : sale.createdByName;
    }

    return "-";
}

function buildVentasSheet(workbook, report) {
    const sheet = workbook.addWorksheet("Ventas");
    setWidths(sheet, [20, 24, 22, 24, 16, 10, 14, 14, 14, 12]);
    sheet.pageSetup.fitToPage = true;
    sheet.pageSetup.orientation = "landscape";
    sheet.pageSetup.paperSize = 9;
    sheet.pageSetup.fitToWidth = 1;
    sheet.pageSetup.fitToHeight = 0;
    sheet.printTitleRows = "1:3";

    mergeTitle(sheet, 1, 10, "Detalle de ventas");
    sheet.mergeCells(2, 1, 2, 10);
    setCell(sheet, 2, 1, "Las ventas anuladas no suman en los ingresos.", { font: COLORS.metaFont });

    setHeaderRow(sheet, 3, ["Fecha", "Cliente", "Estilista", "Facturado por", "Método", "Ítems", "Subtotal", "ISV 15 %", "Total", "Estado"], [5, 6, 7, 8]);

    let row = 4;
    if (report.sales.length) {
        report.sales.forEach((sale) => {
            const isVoided = sale.status === "Anulada";
            setDataRow(sheet, row, [
                sale.createdAt ? new Date(sale.createdAt) : null,
                sale.clientName || "",
                sale.stylistName || "Venta directa",
                billedByLabelSale(sale),
                sale.paymentMethod,
                sale.itemsCount,
                sale.subtotalAmount,
                sale.taxAmount,
                sale.totalAmount,
                sale.status
            ], {
                font: isVoided ? COLORS.mutedFont : COLORS.bodyFont,
                rightAligned: [5, 6, 7, 8],
                numFmts: {
                    0: DATETIME_FORMAT,
                    6: MONEY_FORMAT,
                    7: MONEY_FORMAT,
                    8: MONEY_FORMAT
                }
            });
            row += 1;
        });
    } else {
        sheet.mergeCells(row, 1, row, 10);
        setCell(sheet, row, 1, "Sin ventas registradas en el período seleccionado.", { font: COLORS.mutedFont, alignment: { horizontal: "center" } });
        row += 1;
    }

    const issued = report.sales.filter((sale) => sale.status !== "Anulada");
    const totalSubtotal = issued.reduce((sum, sale) => sum + Number(sale.subtotalAmount || 0), 0);
    const totalTax = issued.reduce((sum, sale) => sum + Number(sale.taxAmount || 0), 0);
    const totalAmount = issued.reduce((sum, sale) => sum + Number(sale.totalAmount || 0), 0);

    setDataRow(sheet, row, ["", "", "", "", "", "", totalSubtotal, totalTax, totalAmount, ""], {
        font: COLORS.totalFont,
        fill: COLORS.totalFill,
        rightAligned: [5, 6, 7, 8],
        numFmts: { 6: MONEY_FORMAT, 7: MONEY_FORMAT, 8: MONEY_FORMAT }
    });
    sheet.mergeCells(row, 1, row, 5);
    setCell(sheet, row, 1, "Totales de ventas válidas", {
        font: COLORS.totalFont,
        fill: COLORS.totalFill,
        border: COLORS.thinBorder,
        alignment: { horizontal: "right", vertical: "middle" }
    });
}

export async function downloadReportExcel(report, periodText, stylistName) {
    const workbook = new ExcelJS.Workbook();
    workbook.creator = "SalonPOS";
    workbook.created = new Date();

    buildResumenSheet(workbook, report, periodText, stylistName);
    buildVentasSheet(workbook, report);

    const buffer = await workbook.xlsx.writeBuffer();
    const blob = new Blob([buffer], {
        type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    });
    const url = URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = url;
    link.download = `reporte-${String(report.fromDate).slice(0, 10)}-${String(report.toDate).slice(0, 10)}.xlsx`;
    document.body.appendChild(link);
    link.click();
    link.remove();
    URL.revokeObjectURL(url);
}

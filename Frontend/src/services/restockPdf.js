import { jsPDF } from "jspdf";
import { formatTime12h } from "../data/time";
import { getRestockDocumentName } from "./restockName";

export { getRestockDocumentName };

const DATE_FORMAT = new Intl.DateTimeFormat("es-HN", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric"
});

function formatDateLabel(value) {
    const date = new Date(value);
    if (Number.isNaN(date.getTime())) {
        return "-";
    }
    return `${DATE_FORMAT.format(date)} · ${formatTime12h(date)}`;
}

function wrapLines(doc, text, maxWidth) {
    return doc.splitTextToSize(String(text || "-"), maxWidth);
}

export function buildRestockPdf(restock) {
    const doc = new jsPDF({ unit: "pt", format: "letter" });
    const pageWidth = doc.internal.pageSize.getWidth();
    const margin = 48;
    const contentWidth = pageWidth - margin * 2;
    let y = margin + 6;

    doc.setFont("times", "italic");
    doc.setFontSize(28);
    doc.setTextColor(42, 34, 28);
    doc.text("SalonPOS", margin, y);

    doc.setFont("helvetica", "bold");
    doc.setFontSize(10);
    doc.setTextColor(133, 109, 94);
    doc.text("SOLICITUD DE REPOSICIÓN", margin, y + 22);

    doc.setFont("times", "italic");
    doc.setFontSize(15);
    doc.setTextColor(42, 34, 28);
    const number = `REP-${String(restock.id).padStart(4, "0")}`;
    doc.text(number, pageWidth - margin, y, { align: "right" });

    y += 42;
    doc.setDrawColor(201, 162, 39);
    doc.setLineWidth(2);
    doc.line(margin, y, pageWidth - margin, y);
    y += 28;

    const rows = [
        ["Proveedor", restock.supplierName || "-"],
        ["Contacto", restock.supplierContact || "-"],
        ["Teléfono", restock.supplierPhone || "-"],
        ["Correo", restock.supplierEmail || "-"],
        ["Fecha de solicitud", formatDateLabel(restock.requestedAt)],
        ["Estado", "Pendiente"]
    ];

    rows.forEach(([label, value]) => {
        doc.setFont("helvetica", "bold");
        doc.setFontSize(10);
        doc.setTextColor(133, 109, 94);
        doc.text(`${label}:`, margin, y);

        doc.setFont("helvetica", "normal");
        doc.setTextColor(42, 34, 28);
        const lines = wrapLines(doc, value, contentWidth - 170);
        doc.text(lines, margin + 150, y);
        y += Math.max(18, lines.length * 14);
    });

    y += 10;
    doc.setFillColor(243, 234, 222);
    doc.rect(margin, y - 16, contentWidth, 30, "F");
    doc.setFont("helvetica", "bold");
    doc.setFontSize(10);
    doc.setTextColor(42, 34, 28);
    doc.text("Producto", margin + 12, y + 4);
    doc.text("Cantidad a pedir", pageWidth - margin - 12, y + 4, { align: "right" });
    y += 34;

    doc.setFont("times", "italic");
    doc.setFontSize(16);
    doc.setTextColor(42, 34, 28);
    const productLines = wrapLines(doc, restock.productName || "-", contentWidth - 190);
    doc.text(productLines, margin + 12, y);
    doc.setFont("helvetica", "bold");
    doc.setFontSize(14);
    doc.text(String(restock.quantity), pageWidth - margin - 12, y + 4, { align: "right" });
    y += Math.max(24, productLines.length * 18);

    if (restock.notes) {
        y += 10;
        doc.setFont("helvetica", "bold");
        doc.setFontSize(10);
        doc.setTextColor(133, 109, 94);
        doc.text("Nota:", margin, y);
        y += 16;
        doc.setFont("helvetica", "normal");
        doc.setFontSize(11);
        doc.setTextColor(42, 34, 28);
        const noteLines = wrapLines(doc, restock.notes, contentWidth);
        doc.text(noteLines, margin, y);
        y += noteLines.length * 15;
    }

    y += 28;
    doc.setDrawColor(133, 109, 94);
    doc.setLineWidth(0.7);
    doc.line(margin, y, pageWidth - margin, y);
    y += 22;
    doc.setFont("helvetica", "normal");
    doc.setFontSize(9);
    doc.setTextColor(133, 109, 94);
    const footerLines = wrapLines(doc, "Este documento es una solicitud interna generada por SalonPOS. Por favor confirmen disponibilidad y entrega.", contentWidth);
    doc.text(footerLines, pageWidth / 2, y, { align: "center" });

    return doc.output("blob");
}

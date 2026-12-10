export function formatTime12h(value) {
    const raw = String(value || "");
    const timePart = raw.includes("T") ? raw.split("T")[1] : raw;
    const match = timePart.match(/^(\d{1,2}):(\d{2})/);

    if (!match) {
        return "";
    }

    const hours24 = Number(match[1]) % 24;
    const period = hours24 >= 12 ? "pm" : "am";
    const hours12 = hours24 % 12 === 0 ? 12 : hours24 % 12;

    return `${hours12}:${match[2]} ${period}`;
}

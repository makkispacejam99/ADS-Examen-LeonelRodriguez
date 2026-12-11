import { computed, watch } from "vue";
import { formatTime12h } from "../data/time";

const DAY_NAMES = ["Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"];

export function useStylistAvailability({ form, stylists, schedules, appointments, totalMinutes }) {
    const selectedDayName = computed(() => {
        if (!form.value.date) {
            return "";
        }

        const date = new Date(`${form.value.date}T12:00:00`);

        return Number.isNaN(date.getTime()) ? "" : DAY_NAMES[date.getDay()];
    });

    const stylistOptions = computed(() =>
        stylists.value
            .filter((stylist) => stylist.isActive)
            .map((stylist) => ({ stylist, rows: schedulesForDay(stylist.id) }))
            .filter((entry) => entry.rows.length)
            .map((entry) => ({
                value: String(entry.stylist.id),
                label: `${entry.stylist.fullName} · ${entry.rows.map(hoursOf).join(" / ")}`
            }))
    );

    const stylistDaySchedules = computed(() => schedulesForDay(Number(form.value.stylistId)));

    const busyRanges = computed(() => {
        const stylistId = Number(form.value.stylistId);

        if (!stylistId || !form.value.date) {
            return [];
        }

        return appointments.value
            .filter((appointment) =>
                Number(appointment.stylistId) === stylistId &&
                String(appointment.status).toLowerCase() !== "cancelada" &&
                sameDate(appointment.appointmentDate, form.value.date))
            .map((appointment) => {
                const start = toMinutes(timePart(appointment.appointmentDate));
                const duration = (appointment.details || []).reduce(
                    (sum, detail) => sum + (Number(detail.durationMinutes) || 5) * Math.max(1, Number(detail.quantity) || 1),
                    0
                );

                return { start, end: start + Math.max(5, duration) };
            })
            .filter((range) => range.end > range.start);
    });

    const availableSlots = computed(() => {
        const duration = totalMinutes.value > 0 ? totalMinutes.value : 30;
        const slots = [];

        stylistDaySchedules.value.forEach((row) => {
            const end = toMinutes(row.endTime);

            for (let minute = toMinutes(row.startTime); minute + duration <= end; minute += 30) {
                const slot = toInputTime(minute);

                if (!slots.includes(slot)) {
                    slots.push(slot);
                }
            }
        });

        return slots.sort();
    });

    const freeSlots = computed(() =>
        availableSlots.value.filter((slot) => isFreeTime(slot))
    );

    function isFreeTime(value) {
        if (!value) {
            return false;
        }

        const start = toMinutes(value);
        const duration = totalMinutes.value > 0 ? totalMinutes.value : 30;
        const end = start + duration;

        return !busyRanges.value.some((range) => start < range.end && range.start < end);
    }

    function isSlotFree(slot) {
        return freeSlots.value.includes(slot);
    }

    function schedulesForDay(stylistId) {
        if (!stylistId || !selectedDayName.value) {
            return [];
        }

        return schedules.value.filter((row) =>
            Number(row.stylistId) === Number(stylistId) &&
            row.isAvailable !== false &&
            String(row.dayOfWeek || "").trim().toLowerCase() === selectedDayName.value.toLowerCase()
        );
    }

    function hoursOf(row) {
        return `${formatTime12h(row.startTime)} a ${formatTime12h(row.endTime)}`;
    }

    function sameDate(value, date) {
        return String(value || "").slice(0, 10) === date;
    }

    function timePart(value) {
        const text = String(value || "");
        const index = text.indexOf("T");

        return index >= 0 ? text.slice(index + 1) : text;
    }

    function toMinutes(value) {
        const [hours, minutes] = String(value || "").slice(0, 5).split(":").map(Number);

        return Number.isFinite(hours) && Number.isFinite(minutes) ? hours * 60 + minutes : 0;
    }

    function toInputTime(total) {
        const hours = String(Math.floor(total / 60) % 24).padStart(2, "0");
        const minutes = String(total % 60).padStart(2, "0");

        return `${hours}:${minutes}`;
    }

    watch(stylistOptions, (options) => {
        if (form.value.stylistId && !options.some((option) => option.value === form.value.stylistId)) {
            form.value.stylistId = "";
        }
    });

    watch([availableSlots, freeSlots], () => {
        const options = freeSlots.value.length ? freeSlots.value : availableSlots.value;

        if (options.length && !options.includes(form.value.time)) {
            form.value.time = options[0];
        }
    });

    return { selectedDayName, stylistOptions, availableSlots, freeSlots, isFreeTime, isSlotFree };
}

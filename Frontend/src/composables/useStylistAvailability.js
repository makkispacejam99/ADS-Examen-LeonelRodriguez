import { computed, watch } from "vue";
import { formatTime12h } from "../data/time";

const DAY_NAMES = ["Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"];

export function useStylistAvailability({ form, stylists, schedules, totalMinutes }) {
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

    watch([selectedDayName, stylistDaySchedules, totalMinutes], () => {
        if (availableSlots.value.length && !availableSlots.value.includes(form.value.time)) {
            form.value.time = availableSlots.value[0];
        }
    });

    return { selectedDayName, stylistOptions, availableSlots };
}

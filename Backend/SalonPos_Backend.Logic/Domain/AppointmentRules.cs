using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public class AppointmentRules
{
    public const int SlotIncrementMinutes = 5;

    private static readonly Dictionary<DayOfWeek, string> DayMap = new()
    {
        [DayOfWeek.Monday] = "Lunes",
        [DayOfWeek.Tuesday] = "Martes",
        [DayOfWeek.Wednesday] = "Miercoles",
        [DayOfWeek.Thursday] = "Jueves",
        [DayOfWeek.Friday] = "Viernes",
        [DayOfWeek.Saturday] = "Sabado",
        [DayOfWeek.Sunday] = "Domingo"
    };

    public string GetCanonicalDayName(DateTime appointmentDate)
    {
        if (!DayMap.TryGetValue(appointmentDate.DayOfWeek, out var dayName))
        {
            throw new DomainRuleException("No se pudo determinar un dia de la semana valido para la fecha seleccionada.");
        }

        return dayName;
    }

    public void ValidateAppointmentDate(DateTime appointmentDate, DateTime currentTime)
    {
        if (appointmentDate.Date < currentTime.Date)
        {
            throw new DomainRuleException("No se puede agendar una cita en una fecha pasada.");
        }
    }

    public void ValidateDurationMinutes(int durationMinutes)
    {
        if (durationMinutes <= 0)
        {
            throw new DomainRuleException("La duracion de la cita debe ser mayor a cero minutos.");
        }

        if (durationMinutes % SlotIncrementMinutes != 0)
        {
            throw new DomainRuleException("La duracion de la cita debe estar en incrementos de 5 minutos.");
        }
    }

    public bool HasOverlap(TimeSpan startA, TimeSpan endA, TimeSpan startB, TimeSpan endB)
    {
        return startA < endB && startB < endA;
    }
}
using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public class ScheduleRules
{
    public bool ValidateTimeRange(TimeSpan startTime, TimeSpan endTime)
    {
        try
        {
            if (endTime <= startTime)
            {
                throw new DomainRuleException("La hora de fin debe ser mayor que la hora de inicio.");
            }

            return true;
        }
        catch (DomainRuleException)
        {
            throw;
        }
    }

    public bool ValidateAppointmentDate(DateTime appointmentDate)
    {
        try
        {
            if (appointmentDate == default)
            {
                throw new DomainRuleException("La fecha de la cita es obligatoria.");
            }

            return true;
        }
        catch (DomainRuleException)
        {
            throw;
        }
    }
}
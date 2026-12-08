using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.DTOs;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<Appointment>> GetAllAsync(DateTime? date = null, int? stylistId = null, int? clientId = null);
    Task<Appointment> GetByIdAsync(int id);
    Task<Appointment> CreateAsync(CreateAppointmentDto dto);
    Task<Appointment> UpdateStatusAsync(int id, string status);
    Task DeleteAsync(int id);
}
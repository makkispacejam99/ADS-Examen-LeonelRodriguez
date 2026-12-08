using SalonPos_Backend.Logic.Dtos;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IBillingService
{
    Task<SaleResponseDto> CreateSaleAsync(CreateSaleRequestDto request);
    Task<SaleResponseDto?> GetSaleByIdAsync(int saleId);
    Task<CancelAppointmentResponseDto> CancelAppointmentAsync(int appointmentId, CancelAppointmentRequestDto request);
}
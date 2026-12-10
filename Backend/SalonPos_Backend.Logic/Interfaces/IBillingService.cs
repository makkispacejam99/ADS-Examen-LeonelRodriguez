using SalonPos_Backend.Logic.Dtos;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IBillingService
{
    Task<SaleResponseDto> CreateSaleAsync(CreateSaleRequestDto request, int? userId = null);
    Task<SaleResponseDto?> GetSaleByIdAsync(int saleId);
    Task<List<SaleHistoryItemDto>> GetSalesHistoryAsync(
        string? status = null,
        string? paymentMethod = null,
        DateTime? fromDate = null,
        DateTime? toDate = null);
    Task<VoidSaleResponseDto> VoidSaleAsync(int saleId, VoidSaleRequestDto request);
    Task<CancelAppointmentResponseDto> CancelAppointmentAsync(int appointmentId, CancelAppointmentRequestDto request, int? userId = null);
}
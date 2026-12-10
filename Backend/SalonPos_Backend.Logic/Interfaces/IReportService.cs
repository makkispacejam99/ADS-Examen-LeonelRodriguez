using SalonPos_Backend.Logic.Dtos;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IReportService
{
    Task<ReportSummaryDto> GetSummaryAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? paymentMethod = null,
        int? stylistId = null);

    Task<CancelledAppointmentsAuditResponseDto> GetCancelledAppointmentsAuditAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int? stylistId = null,
        string? reason = null,
        string? search = null);
}

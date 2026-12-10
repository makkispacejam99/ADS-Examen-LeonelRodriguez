using SalonPos_Backend.Logic.Dtos;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IReportService
{
    Task<ReportSummaryDto> GetSummaryAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? paymentMethod = null,
        int? stylistId = null);
}

using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Dtos;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;

public class ReportService : IReportService
{
    private readonly SalonPos_Backend.Data.DbContext _dbContext;
    private readonly BillingRules _billingRules;

    public ReportService(
        SalonPos_Backend.Data.DbContext dbContext,
        BillingRules billingRules)
    {
        _dbContext = dbContext;
        _billingRules = billingRules;
    }

    public async Task<ReportSummaryDto> GetSummaryAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? paymentMethod = null,
        int? stylistId = null)
    {
        var from = (fromDate ?? DateTime.Today).Date;
        var to = (toDate ?? from).Date;

        if (to < from)
        {
            (from, to) = (to, from);
        }

        var endBoundary = to.AddDays(1);
        string? normalizedMethod = null;

        if (!string.IsNullOrWhiteSpace(paymentMethod))
        {
            normalizedMethod = _billingRules.NormalizePaymentMethod(paymentMethod);
        }

        var salesQuery = _dbContext.Sales
            .AsNoTracking()
            .Where(s => s.CreatedAt >= from && s.CreatedAt < endBoundary);

        if (normalizedMethod is not null)
        {
            salesQuery = salesQuery.Where(s => s.PaymentMethod == normalizedMethod);
        }

        if (stylistId.HasValue)
        {
            var requestedStylistId = stylistId.Value;
            salesQuery = salesQuery.Where(s => s.Appointment != null && s.Appointment.StylistId == requestedStylistId);
        }

        var sales = await salesQuery
            .OrderByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.Id)
            .Select(s => new ReportSaleDto
            {
                Id = s.Id,
                CreatedAt = s.CreatedAt,
                VoidedAt = s.VoidedAt,
                VoidReason = s.VoidReason,
                VoidNotes = s.VoidNotes,
                Status = s.Status,
                ClientName = s.Client != null ? s.Client.FullName : string.Empty,
                StylistName = s.Appointment != null && s.Appointment.Stylist != null
                    ? s.Appointment.Stylist.FullName
                    : null,
                CreatedByName = s.CreatedByUser != null ? s.CreatedByUser.FullName : null,
                CreatedByRole = s.CreatedByUser != null && s.CreatedByUser.Role != null ? s.CreatedByUser.Role.Name : null,
                PaymentMethod = s.PaymentMethod,
                SubtotalAmount = s.SubtotalAmount,
                TaxAmount = s.TaxAmount,
                TotalAmount = s.TotalAmount,
                ItemsCount = s.Details.Sum(d => d.Quantity)
            })
            .ToListAsync();

        var appointmentDates = _dbContext.Appointments
            .AsNoTracking()
            .Where(a => a.AppointmentDate >= from && a.AppointmentDate < endBoundary);

        var statuses = await appointmentDates
            .GroupBy(a => a.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        var cancelledAppointmentsQuery = appointmentDates
            .Where(a => a.Status == "Cancelada");

        if (stylistId.HasValue)
        {
            var requestedStylistId = stylistId.Value;
            cancelledAppointmentsQuery = cancelledAppointmentsQuery.Where(a => a.StylistId == requestedStylistId);
        }

        var cancelledAppointments = await cancelledAppointmentsQuery
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.Id)
            .Select(a => new ReportCancelledAppointmentDto
            {
                Id = a.Id,
                AppointmentDate = a.AppointmentDate,
                ClientName = a.Client != null ? a.Client.FullName : string.Empty,
                StylistName = a.Stylist != null ? a.Stylist.FullName : string.Empty,
                Services = string.Join(", ", a.Details.Select(d => d.Service != null ? d.Service.Name : string.Empty)),
                Reason = a.CancellationReason != null && a.CancellationReason.Trim() != string.Empty
                    ? a.CancellationReason
                    : a.CancellationNotes,
                CancelledByName = a.CancelledByUser != null ? a.CancelledByUser.FullName : null,
                CancelledByRole = a.CancelledByUser != null && a.CancelledByUser.Role != null ? a.CancelledByUser.Role.Name : null,
                TotalAmount = a.TotalAmount
            })
            .ToListAsync();

        var voidedSales = sales
            .Where(s => string.Equals(s.Status, InvoiceVoidRules.StatusVoided, StringComparison.OrdinalIgnoreCase))
            .Select(s => new ReportVoidedSaleDto
            {
                Id = s.Id,
                CreatedAt = s.CreatedAt,
                VoidedAt = s.VoidedAt,
                ClientName = s.ClientName,
                StylistName = s.StylistName,
                CreatedByName = s.CreatedByName,
                CreatedByRole = s.CreatedByRole,
                PaymentMethod = s.PaymentMethod,
                ItemsCount = s.ItemsCount,
                TotalAmount = s.TotalAmount,
                Reason = string.IsNullOrWhiteSpace(s.VoidReason) ? s.VoidNotes : s.VoidReason
            })
            .ToList();

        var serviceRanking = await BuildServiceRankingAsync(from, endBoundary, stylistId);

        var voidedCount = sales.Count(s => string.Equals(s.Status, InvoiceVoidRules.StatusVoided, StringComparison.OrdinalIgnoreCase));
        var issuedSales = sales
            .Where(s => !string.Equals(s.Status, InvoiceVoidRules.StatusVoided, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return new ReportSummaryDto
        {
            FromDate = from,
            ToDate = to,
            PaymentMethod = normalizedMethod,
            StylistId = stylistId,
            SubtotalAmount = issuedSales.Sum(s => s.SubtotalAmount),
            TaxAmount = issuedSales.Sum(s => s.TaxAmount),
            TotalAmount = issuedSales.Sum(s => s.TotalAmount),
            SalesCount = issuedSales.Count,
            VoidedSalesCount = voidedCount,
            AppointmentsCount = statuses.Sum(s => s.Count),
            CompletedAppointments = statuses.FirstOrDefault(s => s.Status == "Completada")?.Count ?? 0,
            CancelledAppointments = statuses.FirstOrDefault(s => s.Status == "Cancelada")?.Count ?? 0,
            PaymentMethods = BuildPaymentMethods(issuedSales),
            TopServices = serviceRanking.OrderByDescending(s => s.Quantity).ThenByDescending(s => s.TotalAmount).Take(3).ToList(),
            LeastServices = serviceRanking.OrderBy(s => s.Quantity).ThenBy(s => s.TotalAmount).Take(3).ToList(),
            Sales = sales,
            CancelledAppointmentsList = cancelledAppointments,
            VoidedSales = voidedSales
        };
    }

    public async Task<CancelledAppointmentsAuditResponseDto> GetCancelledAppointmentsAuditAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int? stylistId = null,
        string? reason = null,
        string? search = null)
    {
        var from = (fromDate ?? DateTime.Today).Date;
        var to = (toDate ?? from).Date;

        if (to < from)
        {
            (from, to) = (to, from);
        }

        var endBoundary = to.AddDays(1);
        string? normalizedReason = null;

        if (!string.IsNullOrWhiteSpace(reason))
        {
            normalizedReason = CancellationRules.NormalizeAndValidateReason(reason.Trim());
        }

        var cleanSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var query = _dbContext.Appointments
            .AsNoTracking()
            .Where(a => a.Status == "Cancelada" && a.AppointmentDate >= from && a.AppointmentDate < endBoundary);

        if (stylistId.HasValue)
        {
            var requestedStylistId = stylistId.Value;
            query = query.Where(a => a.StylistId == requestedStylistId);
        }

        if (normalizedReason is not null)
        {
            var expectedReason = normalizedReason;
            query = query.Where(a => a.CancellationReason == expectedReason);
        }

        if (cleanSearch is not null)
        {
            var term = cleanSearch;
            query = query.Where(a => a.Client.FullName.Contains(term));
        }

        var items = await query
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.Id)
            .Select(a => new CancelledAppointmentAuditDto
            {
                Id = a.Id,
                AppointmentDate = a.AppointmentDate,
                ClientName = a.Client != null ? a.Client.FullName : string.Empty,
                StylistName = a.Stylist != null ? a.Stylist.FullName : string.Empty,
                Services = string.Join(", ", a.Details.Select(d => d.Service != null ? d.Service.Name : string.Empty)),
                Reason = a.CancellationReason,
                Justification = a.CancellationNotes,
                CancelledByName = a.CancelledByUser != null ? a.CancelledByUser.FullName : null,
                CancelledByRole = a.CancelledByUser != null && a.CancelledByUser.Role != null ? a.CancelledByUser.Role.Name : null,
                TotalAmount = a.TotalAmount
            })
            .ToListAsync();

        var voidedSalesQuery = _dbContext.Sales
            .AsNoTracking()
            .Where(s => s.Status == InvoiceVoidRules.StatusVoided && s.CreatedAt >= from && s.CreatedAt < endBoundary);

        if (stylistId.HasValue)
        {
            var requestedStylistId = stylistId.Value;
            voidedSalesQuery = voidedSalesQuery.Where(s => s.Appointment != null && s.Appointment.StylistId == requestedStylistId);
        }

        if (cleanSearch is not null)
        {
            var term = cleanSearch;
            voidedSalesQuery = voidedSalesQuery.Where(s => s.Client.FullName.Contains(term));
        }

        var voidedSales = await voidedSalesQuery
            .OrderByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.Id)
            .Select(s => new VoidedSaleAuditDto
            {
                Id = s.Id,
                CreatedAt = s.CreatedAt,
                VoidedAt = s.VoidedAt,
                ClientName = s.Client != null ? s.Client.FullName : string.Empty,
                StylistName = s.Appointment != null && s.Appointment.Stylist != null ? s.Appointment.Stylist.FullName : null,
                CreatedByName = s.CreatedByUser != null ? s.CreatedByUser.FullName : null,
                CreatedByRole = s.CreatedByUser != null && s.CreatedByUser.Role != null ? s.CreatedByUser.Role.Name : null,
                PaymentMethod = s.PaymentMethod,
                ItemsCount = s.Details.Sum(d => d.Quantity),
                TotalAmount = s.TotalAmount,
                Reason = s.VoidReason,
                Justification = s.VoidNotes
            })
            .ToListAsync();

        return new CancelledAppointmentsAuditResponseDto
        {
            FromDate = from,
            ToDate = to,
            StylistId = stylistId,
            Reason = normalizedReason,
            Search = cleanSearch,
            TotalCount = items.Count,
            TotalAmount = items.Sum(item => item.TotalAmount),
            VoidedSalesCount = voidedSales.Count,
            VoidedSalesAmount = voidedSales.Sum(item => item.TotalAmount),
            Items = items,
            VoidedSales = voidedSales
        };
    }

    private static List<ReportPaymentMethodDto> BuildPaymentMethods(List<ReportSaleDto> issuedSales)
    {
        var totals = issuedSales
            .GroupBy(s => s.PaymentMethod)
            .ToDictionary(g => g.Key, g => new ReportPaymentMethodDto
            {
                PaymentMethod = g.Key,
                SalesCount = g.Count(),
                TotalAmount = g.Sum(s => s.TotalAmount)
            });

        return BillingRules.PaymentMethods
            .Select(method => totals.TryGetValue(method, out var total)
                ? total
                : new ReportPaymentMethodDto { PaymentMethod = method })
            .Concat(totals.Values.Where(t => !BillingRules.PaymentMethods.Contains(t.PaymentMethod)))
            .OrderByDescending(t => t.TotalAmount)
            .ToList();
    }

    private async Task<List<ReportServiceDto>> BuildServiceRankingAsync(
        DateTime from,
        DateTime endBoundary,
        int? stylistId)
    {
        var query = _dbContext.SaleDetails
            .AsNoTracking()
            .Where(d => d.Sale != null
                && d.Sale.CreatedAt >= from
                && d.Sale.CreatedAt < endBoundary
                && d.Sale.Status != InvoiceVoidRules.StatusVoided
                && d.ServiceId.HasValue);

        if (stylistId.HasValue)
        {
            var requestedStylistId = stylistId.Value;
            query = query.Where(d => d.Sale.Appointment != null
                && d.Sale.Appointment.StylistId == requestedStylistId);
        }

        return await query
            .GroupBy(d => d.Service != null ? d.Service.Name : string.Empty)
            .Select(g => new ReportServiceDto
            {
                ServiceName = g.Key,
                Quantity = g.Sum(d => d.Quantity),
                TotalAmount = g.Sum(d => d.Subtotal)
            })
            .OrderByDescending(g => g.Quantity)
            .ThenByDescending(g => g.TotalAmount)
            .ToListAsync();
    }
}

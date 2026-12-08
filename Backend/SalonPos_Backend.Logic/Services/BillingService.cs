using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Dtos;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;

public class BillingService : IBillingService
{
    private readonly SalonPos_Backend.Data.DbContext _dbContext;
    private readonly BillingRules _billingRules;

    public BillingService(
        SalonPos_Backend.Data.DbContext dbContext,
        BillingRules billingRules)
    {
        _dbContext = dbContext;
        _billingRules = billingRules;
    }

    public async Task<SaleResponseDto> CreateSaleAsync(CreateSaleRequestDto request)
    {
        Appointment? appointment = null;
        int clientId = request.ClientId;

        if (request.AppointmentId.HasValue)
        {
            appointment = await _dbContext.Appointments
                .Include(a => a.Details)
                .FirstOrDefaultAsync(a => a.Id == request.AppointmentId.Value);

            if (appointment is null)
            {
                throw new EntityNotFoundException($"No se encontro la cita con el id {request.AppointmentId.Value}.");
            }

            if (string.Equals(appointment.Status, "Cancelada", StringComparison.OrdinalIgnoreCase))
            {
                throw new DomainRuleException("No se puede cobrar una cita que fue cancelada.");
            }

            if (string.Equals(appointment.Status, "Completada", StringComparison.OrdinalIgnoreCase))
            {
                throw new DomainRuleException("La cita ya se encuentra completada y cobrada.");
            }

            var alreadyBilled = await _dbContext.Sales.AnyAsync(s => s.AppointmentId == appointment.Id);
            if (alreadyBilled)
            {
                throw new DomainRuleException("Esta cita ya tiene un cobro registrado.");
            }

            clientId = appointment.ClientId;
        }

        var client = await _dbContext.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == clientId);

        if (client is null)
        {
            throw new EntityNotFoundException($"No se encontro el cliente con el id {clientId}.");
        }

        var itemsToBill = ResolveItems(request, appointment);
        var serviceIds = itemsToBill.Select(i => i.ServiceId).Distinct().ToList();

        var services = await _dbContext.Services
            .AsNoTracking()
            .Where(s => serviceIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id);

        foreach (var item in itemsToBill)
        {
            if (!services.TryGetValue(item.ServiceId, out var svc))
            {
                throw new EntityNotFoundException($"No se encontro el servicio con el id {item.ServiceId}.");
            }

            if (!svc.IsActive)
            {
                throw new DomainRuleException($"El servicio '{svc.Name}' no esta disponible para cobro.");
            }
        }

        var totals = _billingRules.CalculateTotals(
            itemsToBill.Select(i => (services[i.ServiceId].Price, i.Quantity)),
            request.PaymentMethod,
            request.AmountReceived,
            request.PaymentReference);

        var normalizedMethod = _billingRules.NormalizePaymentMethod(request.PaymentMethod);
        var normalizedReference = string.IsNullOrWhiteSpace(request.PaymentReference)
            ? null
            : request.PaymentReference.Trim();

        var sale = new Sale
        {
            CreatedAt = DateTime.Now,
            Status = InvoiceVoidRules.StatusIssued,
            PaymentMethod = normalizedMethod,
            PaymentReference = normalizedReference,
            SubtotalAmount = totals.SubtotalAmount,
            TaxAmount = totals.TaxAmount,
            TotalAmount = totals.TotalAmount,
            AmountReceived = string.Equals(normalizedMethod, "Efectivo", StringComparison.OrdinalIgnoreCase)
                ? Math.Round(request.AmountReceived, 2, MidpointRounding.AwayFromZero)
                : totals.TotalAmount,
            ChangeAmount = totals.ChangeAmount,
            Notes = request.Notes?.Trim() ?? string.Empty,
            AppointmentId = appointment?.Id,
            ClientId = clientId,
            Details = itemsToBill.Select(i =>
            {
                var unitPrice = services[i.ServiceId].Price;
                var lineSubtotal = Math.Round(unitPrice * i.Quantity, 2, MidpointRounding.AwayFromZero);
                return new SaleDetail
                {
                    ServiceId = i.ServiceId,
                    Quantity = i.Quantity,
                    UnitPrice = unitPrice,
                    Subtotal = lineSubtotal
                };
            }).ToList()
        };

        if (appointment is not null)
        {
            appointment.Status = "Completada";
        }

        _dbContext.Sales.Add(sale);
        await _dbContext.SaveChangesAsync();

        return MapToSaleResponse(sale, client.FullName, services, appointment?.Status ?? "Directa");
    }

    public async Task<SaleResponseDto?> GetSaleByIdAsync(int saleId)
    {
        var sale = await _dbContext.Sales
            .AsNoTracking()
            .Include(s => s.Client)
            .Include(s => s.Appointment)
            .Include(s => s.Details)
                .ThenInclude(d => d.Service)
            .FirstOrDefaultAsync(s => s.Id == saleId);

        if (sale is null)
        {
            return null;
        }

        var serviceMap = sale.Details
            .GroupBy(d => d.ServiceId)
            .ToDictionary(g => g.Key, g => g.First().Service);

        return MapToSaleResponse(
            sale,
            sale.Client?.FullName ?? string.Empty,
            serviceMap,
            sale.Appointment?.Status ?? "Directa");
    }

    public async Task<List<SaleHistoryItemDto>> GetSalesHistoryAsync(
        string? status = null,
        string? paymentMethod = null,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        var query = _dbContext.Sales
            .AsNoTracking()
            .Include(s => s.Client)
            .Include(s => s.Details)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.Trim();
            query = query.Where(s => s.Status == normalizedStatus);
        }

        if (!string.IsNullOrWhiteSpace(paymentMethod))
        {
            var normalizedMethod = _billingRules.NormalizePaymentMethod(paymentMethod);
            query = query.Where(s => s.PaymentMethod == normalizedMethod);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(s => s.CreatedAt >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(s => s.CreatedAt <= toDate.Value);
        }

        return await query
            .OrderByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.Id)
            .Select(s => new SaleHistoryItemDto
            {
                Id = s.Id,
                CreatedAt = s.CreatedAt,
                Status = s.Status,
                AppointmentId = s.AppointmentId,
                ClientId = s.ClientId,
                ClientName = s.Client != null ? s.Client.FullName : string.Empty,
                PaymentMethod = s.PaymentMethod,
                PaymentReference = s.PaymentReference,
                SubtotalAmount = s.SubtotalAmount,
                TaxAmount = s.TaxAmount,
                TotalAmount = s.TotalAmount,
                ItemsCount = s.Details.Sum(d => d.Quantity),
                VoidReason = s.VoidReason
            })
            .ToListAsync();
    }

    public async Task<VoidSaleResponseDto> VoidSaleAsync(int saleId, VoidSaleRequestDto request)
    {
        var sale = await _dbContext.Sales
            .FirstOrDefaultAsync(s => s.Id == saleId);

        if (sale is null)
        {
            throw new EntityNotFoundException($"No se encontro la factura con el id {saleId}.");
        }

        InvoiceVoidRules.ValidateVoid(
            sale.Status,
            request.VoidReason,
            request.VoidNotes);

        var normalizedReason = InvoiceVoidRules.NormalizeAndValidateReason(request.VoidReason);
        var normalizedNotes = string.IsNullOrWhiteSpace(request.VoidNotes)
            ? null
            : request.VoidNotes.Trim();

        sale.Status = InvoiceVoidRules.StatusVoided;
        sale.VoidedAt = DateTime.Now;
        sale.VoidReason = normalizedReason;
        sale.VoidNotes = normalizedNotes;

        await _dbContext.SaveChangesAsync();

        return new VoidSaleResponseDto
        {
            SaleId = sale.Id,
            Status = sale.Status,
            VoidedAt = sale.VoidedAt.Value,
            VoidReason = sale.VoidReason,
            VoidNotes = sale.VoidNotes
        };
    }

    public async Task<CancelAppointmentResponseDto> CancelAppointmentAsync(
        int appointmentId,
        CancelAppointmentRequestDto request)
    {
        var appointment = await _dbContext.Appointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment is null)
        {
            throw new EntityNotFoundException($"No se encontro la cita con el id {appointmentId}.");
        }

        var hasExistingSale = await _dbContext.Sales.AnyAsync(s => s.AppointmentId == appointmentId);

        CancellationRules.ValidateCancellation(
            appointment.Status,
            hasExistingSale,
            request.CancellationReason,
            request.CancellationNotes);

        var normalizedReason = CancellationRules.NormalizeAndValidateReason(request.CancellationReason);
        var normalizedNotes = string.IsNullOrWhiteSpace(request.CancellationNotes)
            ? null
            : request.CancellationNotes.Trim();

        appointment.Status = "Cancelada";
        appointment.CancellationReason = normalizedReason;
        appointment.CancellationNotes = normalizedNotes;

        await _dbContext.SaveChangesAsync();

        return new CancelAppointmentResponseDto
        {
            AppointmentId = appointment.Id,
            Status = appointment.Status,
            CancellationReason = appointment.CancellationReason,
            CancellationNotes = appointment.CancellationNotes
        };
    }

    private static List<SaleItemRequestDto> ResolveItems(
        CreateSaleRequestDto request,
        Appointment? appointment)
    {
        if (request.Items.Count > 0)
        {
            return request.Items;
        }

        if (appointment is not null && appointment.Details.Count > 0)
        {
            return appointment.Details
                .Select(d => new SaleItemRequestDto
                {
                    ServiceId = d.ServiceId,
                    Quantity = d.Quantity > 0 ? d.Quantity : 1
                })
                .ToList();
        }

        return new List<SaleItemRequestDto>();
    }

    private static SaleResponseDto MapToSaleResponse(
        Sale sale,
        string clientName,
        IReadOnlyDictionary<int, Service> services,
        string appointmentStatus)
    {
        return new SaleResponseDto
        {
            Id = sale.Id,
            CreatedAt = sale.CreatedAt,
            Status = sale.Status,
            AppointmentId = sale.AppointmentId,
            AppointmentStatus = appointmentStatus,
            ClientId = sale.ClientId,
            ClientName = clientName,
            PaymentMethod = sale.PaymentMethod,
            PaymentReference = sale.PaymentReference,
            SubtotalAmount = sale.SubtotalAmount,
            TaxAmount = sale.TaxAmount,
            TotalAmount = sale.TotalAmount,
            AmountReceived = sale.AmountReceived,
            ChangeAmount = sale.ChangeAmount,
            Notes = sale.Notes,
            VoidedAt = sale.VoidedAt,
            VoidReason = sale.VoidReason,
            VoidNotes = sale.VoidNotes,
            Details = sale.Details.Select(d => new SaleDetailResponseDto
            {
                Id = d.Id,
                ServiceId = d.ServiceId,
                ServiceName = services.TryGetValue(d.ServiceId, out var svc) ? svc.Name : string.Empty,
                Quantity = d.Quantity,
                UnitPrice = d.UnitPrice,
                Subtotal = d.Subtotal
            }).ToList()
        };
    }
}
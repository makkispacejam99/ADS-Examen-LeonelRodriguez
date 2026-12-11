using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Dtos;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;
public partial class BillingService
{
    public async Task<VoidSaleResponseDto> VoidSaleAsync(int saleId, VoidSaleRequestDto request)
    {
        var sale = await _dbContext.Sales
            .Include(s => s.Details)
                .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(s => s.Id == saleId);

        if (sale is null)
        {
            throw new EntityNotFoundException($"No se encontro la factura con el id {saleId}.");
        }

        InvoiceVoidRules.ValidateVoid(
            sale.Status,
            request.VoidReason,
            request.VoidNotes);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        foreach (var detail in sale.Details)
        {
            if (detail.ProductId.HasValue && detail.Product is not null)
            {
                detail.Product.CurrentStock += detail.Quantity;
                detail.Product.UpdatedAt = DateTime.Now;
            }
        }

        var normalizedReason = InvoiceVoidRules.NormalizeAndValidateReason(request.VoidReason);
        var normalizedNotes = string.IsNullOrWhiteSpace(request.VoidNotes)
            ? null
            : request.VoidNotes.Trim();

        sale.Status = InvoiceVoidRules.StatusVoided;
        sale.VoidedAt = DateTime.Now;
        sale.VoidReason = normalizedReason;
        sale.VoidNotes = normalizedNotes;

        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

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
        CancelAppointmentRequestDto request,
        int? userId = null)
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
        appointment.CancelledByUserId = userId;

        await _dbContext.SaveChangesAsync();

        return new CancelAppointmentResponseDto
        {
            AppointmentId = appointment.Id,
            Status = appointment.Status,
            CancellationReason = appointment.CancellationReason,
            CancellationNotes = appointment.CancellationNotes
        };
    }

    private async Task<List<(decimal UnitPrice, int Quantity)>> BuildPriceItemsAsync(List<SaleItemRequestDto> items)
    {
        var serviceIds = items
            .Where(i => i.ServiceId.HasValue)
            .Select(i => i.ServiceId!.Value)
            .Distinct()
            .ToList();

        var productIds = items
            .Where(i => i.ProductId.HasValue)
            .Select(i => i.ProductId!.Value)
            .Distinct()
            .ToList();

        var servicePrices = await _dbContext.Services
            .AsNoTracking()
            .Where(s => serviceIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Price);

        var productPrices = await _dbContext.Products
            .AsNoTracking()
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.SalePrice);

        var result = new List<(decimal UnitPrice, int Quantity)>();

        foreach (var item in items)
        {
            if (item.ServiceId.HasValue && servicePrices.TryGetValue(item.ServiceId.Value, out var svcPrice))
            {
                result.Add((svcPrice, item.Quantity));
            }
            else if (item.ProductId.HasValue && productPrices.TryGetValue(item.ProductId.Value, out var prodPrice))
            {
                result.Add((prodPrice, item.Quantity));
            }
        }

        return result;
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
                .Where(d => d.ServiceId > 0)
                .Select(d => new SaleItemRequestDto
                {
                    ServiceId = d.ServiceId,
                    ProductId = null,
                    Quantity = d.Quantity > 0 ? d.Quantity : 1
                })
                .ToList();
        }

        return new List<SaleItemRequestDto>();
    }

    private static SaleResponseDto MapToSaleResponse(
        Sale sale,
        string clientName,
        string appointmentStatus,
        List<SaleDetailResponseDto> details,
        string? createdByName = null,
        int? stylistId = null)
    {
        string? stylistName = null;
        if (stylistId.HasValue)
        {
            stylistName = sale.Appointment?.Stylist?.FullName;
        }

        return new SaleResponseDto
        {
            Id = sale.Id,
            CreatedAt = sale.CreatedAt,
            Status = sale.Status,
            AppointmentId = sale.AppointmentId,
            StylistName = stylistName,
            AppointmentStatus = appointmentStatus,
            ClientId = sale.ClientId,
            ClientName = clientName,
            CreatedByUserId = sale.CreatedByUserId,
            CreatedByName = createdByName,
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
            Details = details
        };
    }
}


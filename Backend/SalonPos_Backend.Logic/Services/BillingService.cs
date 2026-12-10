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

    public async Task<SaleResponseDto> CreateSaleAsync(CreateSaleRequestDto request, int? userId = null)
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

        foreach (var item in itemsToBill)
        {
            var hasService = item.ServiceId.HasValue;
            var hasProduct = item.ProductId.HasValue;

            if (hasService == hasProduct)
            {
                throw new DomainRuleException("Cada detalle de venta debe especificar un servicio o un producto, no ambos ni ninguno.");
            }

            if (item.Quantity <= 0)
            {
                throw new DomainRuleException("La cantidad de cada item debe ser mayor que cero.");
            }
        }

        var totals = _billingRules.CalculateTotals(
            await BuildPriceItemsAsync(itemsToBill),
            request.PaymentMethod,
            request.AmountReceived,
            request.PaymentReference);

        var normalizedMethod = _billingRules.NormalizePaymentMethod(request.PaymentMethod);
        var normalizedReference = string.IsNullOrWhiteSpace(request.PaymentReference)
            ? null
            : request.PaymentReference.Trim();

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        var serviceIds = itemsToBill
            .Where(i => i.ServiceId.HasValue)
            .Select(i => i.ServiceId!.Value)
            .Distinct()
            .ToList();

        var productIds = itemsToBill
            .Where(i => i.ProductId.HasValue)
            .Select(i => i.ProductId!.Value)
            .Distinct()
            .ToList();

        var services = await _dbContext.Services
            .AsNoTracking()
            .Where(s => serviceIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id);

        var products = await _dbContext.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        var lineEntries = new List<(int? ServiceId, int? ProductId, string ItemType, string ItemName, int Quantity, decimal UnitPrice, decimal Subtotal)>();

        foreach (var item in itemsToBill)
        {
            if (item.ServiceId.HasValue)
            {
                if (!services.TryGetValue(item.ServiceId.Value, out var svc))
                {
                    throw new EntityNotFoundException($"No se encontro el servicio con el id {item.ServiceId.Value}.");
                }

                if (!svc.IsActive)
                {
                    throw new DomainRuleException($"El servicio '{svc.Name}' no esta disponible para cobro.");
                }

                var subtotal = Math.Round(svc.Price * item.Quantity, 2, MidpointRounding.AwayFromZero);
                lineEntries.Add((svc.Id, null, "Servicio", svc.Name, item.Quantity, svc.Price, subtotal));
            }
            else
            {
                var productId = item.ProductId!.Value;
                if (!products.TryGetValue(productId, out var prod))
                {
                    throw new EntityNotFoundException($"No se encontro el producto con el id {productId}.");
                }

                if (!prod.IsActive)
                {
                    throw new DomainRuleException($"El producto '{prod.Name}' no esta activo para venta.");
                }

                if (prod.SalePrice <= 0)
                {
                    throw new DomainRuleException($"El producto '{prod.Name}' no tiene un precio de venta configurado.");
                }

                if (prod.CurrentStock < item.Quantity)
                {
                    throw new DomainRuleException($"Stock insuficiente para '{prod.Name}'. Disponible: {prod.CurrentStock}.");
                }

                prod.CurrentStock -= item.Quantity;
                prod.UpdatedAt = DateTime.Now;

                var subtotal = Math.Round(prod.SalePrice * item.Quantity, 2, MidpointRounding.AwayFromZero);
                lineEntries.Add((null, prod.Id, "Producto", prod.Name, item.Quantity, prod.SalePrice, subtotal));
            }
        }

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
            CreatedByUserId = userId,
            Details = lineEntries.Select(e => new SaleDetail
            {
                ServiceId = e.ServiceId,
                ProductId = e.ProductId,
                Quantity = e.Quantity,
                UnitPrice = e.UnitPrice,
                Subtotal = e.Subtotal
            }).ToList()
        };

        if (appointment is not null)
        {
            appointment.Status = "Completada";
        }

        _dbContext.Sales.Add(sale);
        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        var detailResponses = sale.Details.Select((d, idx) => new SaleDetailResponseDto
        {
            Id = d.Id,
            ItemType = lineEntries[idx].ItemType,
            ServiceId = d.ServiceId,
            ProductId = d.ProductId,
            ItemName = lineEntries[idx].ItemName,
            Quantity = d.Quantity,
            UnitPrice = d.UnitPrice,
            Subtotal = d.Subtotal
        }).ToList();

        return MapToSaleResponse(sale, client.FullName, appointment?.Status ?? "Directa", detailResponses, null, appointment?.StylistId);
    }

    public async Task<SaleResponseDto?> GetSaleByIdAsync(int saleId)
    {
        var sale = await _dbContext.Sales
            .AsNoTracking()
            .Include(s => s.Client)
            .Include(s => s.Appointment).ThenInclude(a => a.Stylist)
            .Include(s => s.CreatedByUser)
            .Include(s => s.Details)
                .ThenInclude(d => d.Service)
            .Include(s => s.Details)
                .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(s => s.Id == saleId);

        if (sale is null)
        {
            return null;
        }

        var detailResponses = sale.Details.Select(d =>
        {
            var isProduct = d.ProductId.HasValue;
            return new SaleDetailResponseDto
            {
                Id = d.Id,
                ItemType = isProduct ? "Producto" : "Servicio",
                ServiceId = d.ServiceId,
                ProductId = d.ProductId,
                ItemName = isProduct ? (d.Product?.Name ?? string.Empty) : (d.Service?.Name ?? string.Empty),
                Quantity = d.Quantity,
                UnitPrice = d.UnitPrice,
                Subtotal = d.Subtotal
            };
        }).ToList();

        return MapToSaleResponse(
            sale,
            sale.Client?.FullName ?? string.Empty,
            sale.Appointment?.Status ?? "Directa",
            detailResponses,
            sale.CreatedByUser?.FullName,
            sale.Appointment?.StylistId);
    }

    public async Task<List<SaleHistoryItemDto>> GetSalesHistoryAsync(
        string? status = null,
        string? paymentMethod = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? search = null,
        int? stylistId = null,
        string? type = null)
    {
        var query = _dbContext.Sales
            .AsNoTracking()
            .Include(s => s.Client)
            .Include(s => s.Appointment).ThenInclude(a => a.Stylist)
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
            var startBoundary = fromDate.Value.Date;
            query = query.Where(s => s.CreatedAt >= startBoundary);
        }

        if (toDate.HasValue)
        {
            var endBoundary = toDate.Value.Date.AddDays(1);
            query = query.Where(s => s.CreatedAt < endBoundary);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLower();
            query = query.Where(s => s.Client.FullName.ToLower().Contains(normalizedSearch)
                || s.Id.ToString().Contains(normalizedSearch));
        }

        if (stylistId.HasValue)
        {
            query = query.Where(s => s.Appointment != null && s.Appointment.StylistId == stylistId.Value);
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            var normalizedType = type.Trim();
            if (string.Equals(normalizedType, "Cita", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s => s.AppointmentId != null);
            }
            else if (string.Equals(normalizedType, "Directa", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s => s.AppointmentId == null);
            }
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
                CreatedByUserId = s.CreatedByUserId,
                StylistName = s.Appointment != null && s.Appointment.Stylist != null ? s.Appointment.Stylist.FullName : null,
                Type = s.AppointmentId != null ? "Cita" : "Directa",
                CreatedByName = s.CreatedByUser != null ? s.CreatedByUser.FullName : null,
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
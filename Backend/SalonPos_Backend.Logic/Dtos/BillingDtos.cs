namespace SalonPos_Backend.Logic.Dtos;

public sealed class CreateSaleRequestDto
{
    public int? AppointmentId { get; set; }
    public int ClientId { get; set; }
    public string PaymentMethod { get; set; } = "Efectivo";
    public decimal AmountReceived { get; set; }
    public string? PaymentReference { get; set; }
    public string Notes { get; set; } = string.Empty;
    public List<SaleItemRequestDto> Items { get; set; } = new();
}

public sealed class SaleItemRequestDto
{
    public int? ServiceId { get; set; }
    public int? ProductId { get; set; }
    public int Quantity { get; set; } = 1;
}

public sealed class SaleResponseDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = "Emitida";
    public int? AppointmentId { get; set; }
    public string? StylistName { get; set; }
    public string AppointmentStatus { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int? CreatedByUserId { get; set; }
    public string? CreatedByName { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? PaymentReference { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AmountReceived { get; set; }
    public decimal ChangeAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime? VoidedAt { get; set; }
    public string? VoidReason { get; set; }
    public string? VoidNotes { get; set; }
    public List<SaleDetailResponseDto> Details { get; set; } = new();
}

public sealed class SaleHistoryItemDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = "Emitida";
    public int? AppointmentId { get; set; }
    public string? StylistName { get; set; }
    public string? Type { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int? CreatedByUserId { get; set; }
    public string? CreatedByName { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? PaymentReference { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public int ItemsCount { get; set; }
    public string? VoidReason { get; set; }
}

public sealed class VoidSaleRequestDto
{
    public string VoidReason { get; set; } = string.Empty;
    public string? VoidNotes { get; set; }
}

public sealed class VoidSaleResponseDto
{
    public int SaleId { get; set; }
    public string Status { get; set; } = "Anulada";
    public DateTime VoidedAt { get; set; }
    public string VoidReason { get; set; } = string.Empty;
    public string? VoidNotes { get; set; }
}

public sealed class SaleDetailResponseDto
{
    public int Id { get; set; }
    public string ItemType { get; set; } = "Servicio";
    public int? ServiceId { get; set; }
    public int? ProductId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}

public sealed class CancelAppointmentRequestDto
{
    public string CancellationReason { get; set; } = string.Empty;
    public string? CancellationNotes { get; set; }
}

public sealed class CancelAppointmentResponseDto
{
    public int AppointmentId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string CancellationReason { get; set; } = string.Empty;
    public string? CancellationNotes { get; set; }
}
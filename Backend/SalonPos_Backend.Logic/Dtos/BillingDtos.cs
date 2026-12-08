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
    public int ServiceId { get; set; }
    public int Quantity { get; set; } = 1;
}

public sealed class SaleResponseDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? AppointmentId { get; set; }
    public string AppointmentStatus { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? PaymentReference { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AmountReceived { get; set; }
    public decimal ChangeAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public List<SaleDetailResponseDto> Details { get; set; } = new();
}

public sealed class SaleDetailResponseDto
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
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
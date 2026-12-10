namespace SalonPos_Backend.Logic.Dtos;

public sealed class CancelledAppointmentAuditDto
{
    public int Id { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string StylistName { get; set; } = string.Empty;
    public string Services { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? Justification { get; set; }
    public string? CancelledByName { get; set; }
    public string? CancelledByRole { get; set; }
    public decimal TotalAmount { get; set; }
}

public sealed class VoidedSaleAuditDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? VoidedAt { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string? StylistName { get; set; }
    public string? CreatedByName { get; set; }
    public string? CreatedByRole { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public int ItemsCount { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Reason { get; set; }
    public string? Justification { get; set; }
}

public sealed class CancelledAppointmentsAuditResponseDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int? StylistId { get; set; }
    public string? Reason { get; set; }
    public string? Search { get; set; }
    public int TotalCount { get; set; }
    public decimal TotalAmount { get; set; }
    public int VoidedSalesCount { get; set; }
    public decimal VoidedSalesAmount { get; set; }
    public List<CancelledAppointmentAuditDto> Items { get; set; } = new();
    public List<VoidedSaleAuditDto> VoidedSales { get; set; } = new();
}

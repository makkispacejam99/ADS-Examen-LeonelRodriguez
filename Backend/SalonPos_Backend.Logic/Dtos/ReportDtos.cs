namespace SalonPos_Backend.Logic.Dtos;

public sealed class ReportSummaryDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string? PaymentMethod { get; set; }
    public int? StylistId { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public int SalesCount { get; set; }
    public int VoidedSalesCount { get; set; }
    public int AppointmentsCount { get; set; }
    public int CompletedAppointments { get; set; }
    public int CancelledAppointments { get; set; }
    public List<ReportPaymentMethodDto> PaymentMethods { get; set; } = new();
    public List<ReportServiceDto> TopServices { get; set; } = new();
    public List<ReportServiceDto> LeastServices { get; set; } = new();
    public List<ReportSaleDto> Sales { get; set; } = new();
    public List<ReportCancelledAppointmentDto> CancelledAppointmentsList { get; set; } = new();
    public List<ReportVoidedSaleDto> VoidedSales { get; set; } = new();
}

public sealed class ReportPaymentMethodDto
{
    public string PaymentMethod { get; set; } = string.Empty;
    public int SalesCount { get; set; }
    public decimal TotalAmount { get; set; }
}

public sealed class ReportServiceDto
{
    public string ServiceName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
}

public sealed class ReportSaleDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? VoidedAt { get; set; }
    public string? VoidReason { get; set; }
    public string? VoidNotes { get; set; }
    public string Status { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string? StylistName { get; set; }
    public string? CreatedByName { get; set; }
    public string? CreatedByRole { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public int ItemsCount { get; set; }
}

public sealed class ReportCancelledAppointmentDto
{
    public int Id { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string StylistName { get; set; } = string.Empty;
    public string Services { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? CancelledByName { get; set; }
    public string? CancelledByRole { get; set; }
    public decimal TotalAmount { get; set; }
}

public sealed class ReportVoidedSaleDto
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
}

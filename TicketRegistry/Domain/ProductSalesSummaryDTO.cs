namespace TicketRegistry.Domain;

public class ProductSalesSummaryDTO
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = default!;
    public string? Category { get; set; }
    public int TotalQuantity { get; set; }
    public decimal TotalRevenue { get; set; }
}

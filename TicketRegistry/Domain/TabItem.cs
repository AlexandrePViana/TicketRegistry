namespace TicketRegistry.Domain;

public class TabItem
{
    public int Id { get; set; }

    public int PersonTabId { get; set; }
    public PersonTab PersonTab { get; set; } = default!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;

    public int Quantity { get; set; }
    public decimal UnitPriceSnapshot { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsVoided { get; set; }
}

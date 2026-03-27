namespace TicketRegistry.Domain;
public class TabItemGroupDTO
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public List<TabItem> Items { get; set; } = new();
}

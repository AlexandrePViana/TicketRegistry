namespace TicketRegistry.Domain;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = default!;
    public string? Category { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal DefaultPrice { get; set; }

    public ICollection<TabItem> TabItems { get; set; } = new List<TabItem>();
}
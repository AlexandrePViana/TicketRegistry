namespace TicketRegistry.Domain;

public class PersonTab
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public Event Event { get; set; } = default!;

    public string PersonName { get; set; } = default!;
    public bool IsClosed { get; set; }
    public DateTime? ClosedAt { get; set; }

    public ICollection<TabItem> Items { get; set; } = new List<TabItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
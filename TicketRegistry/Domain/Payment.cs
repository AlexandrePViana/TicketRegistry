namespace TicketRegistry.Domain;

public enum PaymentMethod
{
    Cash = 0,
    Card = 1
}

public class Payment
{
    public int Id { get; set; }

    public int PersonTabId { get; set; }
    public PersonTab PersonTab { get; set; } = default!;

    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime CreatedAt { get; set; }
}

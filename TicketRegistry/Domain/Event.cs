namespace TicketRegistry.Domain;
public enum EventStatus
{
    Open = 0,
    Closed = 1
}

public class Event
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public EventStatus Status { get; set; }

    public ICollection<PersonTab> PersonTabs { get; set; } = new List<PersonTab>();
}

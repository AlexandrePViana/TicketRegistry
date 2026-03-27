namespace TicketRegistry.Domain;

public class EventReportRowDTO
{
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public bool IsOpen { get; set; }
    public int UnpaidTabs { get; set; }
    public decimal PayedAmount { get; set; }
    public decimal MissingAmount { get; set; }
}

using TicketRegistry.Data;
using TicketRegistry.Domain;
using Microsoft.EntityFrameworkCore;

namespace TicketRegistry.Services;

public class EventService
{
    private readonly AppDbContext _db;

    public EventService(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Event>> GetOpenEventsAsync()
        => _db.Events
            .Where(e => e.Status == EventStatus.Open)
            .OrderByDescending(e => e.StartTime)
            .ToListAsync();

    public Task<List<Event>> GetAllEventsAsync()
        => _db.Events
            .OrderByDescending(e => e.StartTime)
            .ToListAsync();

    public async Task<Event> CreateEventAsync(string name)
    {
        var ev = new Event
        {
            Name = name,
            StartTime = DateTime.UtcNow,
            Status = EventStatus.Open
        };

        _db.Events.Add(ev);
        await _db.SaveChangesAsync();
        return ev;
    }

    public async Task CloseEventAsync(int eventId)
    {
        var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == eventId);
        if (ev is null || ev.Status == EventStatus.Closed)
            return;

        ev.Status = EventStatus.Closed;
        ev.EndTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}

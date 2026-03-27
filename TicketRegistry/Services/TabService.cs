using TicketRegistry.Data;
using TicketRegistry.Domain;
using Microsoft.EntityFrameworkCore;

namespace TicketRegistry.Services;

public class TabService
{
    private readonly AppDbContext _db;

    public TabService(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<PersonTab>> GetOpenTabsForEventAsync(int eventId)
        => _db.PersonTabs
            .Include(t => t.Items)
            .ThenInclude(i => i.Product)
            .Include(t => t.Payments)
            .Where(t => t.EventId == eventId && !t.IsClosed)
            .OrderBy(t => t.PersonName)
            .ToListAsync();

    public Task<List<PersonTab>> GetClosedTabsForEventAsync(int eventId)
        => _db.PersonTabs
            .Include(t => t.Items)
            .ThenInclude(i => i.Product)
            .Include(t => t.Payments)
            .Where(t => t.EventId == eventId && t.IsClosed)
            .OrderByDescending(t => t.ClosedAt)
            .ToListAsync();

    public async Task<PersonTab> CreateTabAsync(int eventId, string personName)
    {
        var tab = new PersonTab
        {
            EventId = eventId,
            PersonName = personName,
            IsClosed = false
        };

        _db.PersonTabs.Add(tab);
        await _db.SaveChangesAsync();
        return tab;
    }

    public async Task AddItemAsync(int tabId, int productId, int quantity, decimal unitPrice)
    {
        var tab = await _db.PersonTabs.FirstOrDefaultAsync(t => t.Id == tabId);
        if (tab is null)
            return;

        var total = unitPrice * quantity;

        var item = new TabItem
        {
            PersonTabId = tabId,
            ProductId = productId,
            Quantity = quantity,
            UnitPriceSnapshot = unitPrice,
            TotalPrice = total,
            CreatedAt = DateTime.UtcNow,
            IsVoided = false
        };

        _db.TabItems.Add(item);
        await _db.SaveChangesAsync();
    }

    public async Task VoidItemAsync(int tabItemId)
    {
        var item = await _db.TabItems.FirstOrDefaultAsync(i => i.Id == tabItemId);
        if (item is null)
            return;

        item.IsVoided = true;
        await _db.SaveChangesAsync();
    }

    public async Task RegisterPaymentAsync(int tabId, decimal amount, PaymentMethod method)
    {
        var tab = await _db.PersonTabs.FirstOrDefaultAsync(t => t.Id == tabId);
        if (tab is null)
            return;

        var payment = new Payment
        {
            PersonTabId = tabId,
            Amount = amount,
            Method = method,
            CreatedAt = DateTime.UtcNow
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();
    }

    public async Task CloseTabAsync(int tabId)
    {
        var tab = await _db.PersonTabs.FirstOrDefaultAsync(t => t.Id == tabId);
        if (tab is null || tab.IsClosed)
            return;

        tab.IsClosed = true;
        tab.ClosedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task ReopenTabAsync(int tabId)
    {
        var tab = await _db.PersonTabs.FirstOrDefaultAsync(t => t.Id == tabId);
        if (tab is null || !tab.IsClosed)
            return;

        tab.IsClosed = false;
        tab.ClosedAt = null;
        await _db.SaveChangesAsync();
    }
}

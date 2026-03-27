using TicketRegistry.Data;
using TicketRegistry.Domain;
using Microsoft.EntityFrameworkCore;

namespace TicketRegistry.Services;

public class ReportingService
{
    private readonly AppDbContext _db;

    public ReportingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(decimal cash, decimal card)> GetEventPaymentsByMethodAsync(int eventId)
    {
        var query = _db.Payments
            .Where(p => p.PersonTab.EventId == eventId);

        var cash = await query
            .Where(p => p.Method == PaymentMethod.Cash)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        var card = await query
            .Where(p => p.Method == PaymentMethod.Card)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        return (cash, card);
    }

    public async Task<List<ProductSalesSummaryDTO>> GetProductSalesAsync(int eventId)
    {
        return await _db.TabItems
            .Where(i => i.PersonTab.EventId == eventId && !i.IsVoided)
            .GroupBy(i => new { i.ProductId, i.Product.Name, i.Product.Category })
            .Select(g => new ProductSalesSummaryDTO
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                Category = g.Key.Category,
                TotalQuantity = g.Sum(i => i.Quantity),
                TotalRevenue = g.Sum(i => i.TotalPrice)
            })
            .OrderByDescending(p => p.TotalQuantity)
            .ToListAsync();
    }

    public async Task<List<EventReportRowDTO>> GetEventReportRowsAsync()
    {
        var events = await _db.Events
            .OrderByDescending(e => e.StartTime)
            .ToListAsync();

        var result = new List<EventReportRowDTO>();

        foreach (var ev in events)
        {
            var tabBalances = await _db.PersonTabs
                .Where(t => t.EventId == ev.Id)
                .Select(t => new
                {
                    TabId = t.Id,
                    Sold = t.Items.Where(i => !i.IsVoided).Sum(i => (decimal?)i.TotalPrice) ?? 0m,
                    Paid = t.Payments.Sum(p => (decimal?)p.Amount) ?? 0m
                })
                .ToListAsync();

            var unpaid = tabBalances
                .Where(x => x.Sold > x.Paid)
                .ToList();

            result.Add(new EventReportRowDTO
            {
                EventId = ev.Id,
                EventName = ev.Name,
                StartTime = ev.StartTime,
                IsOpen = ev.Status == EventStatus.Open,
                UnpaidTabs = unpaid.Count,
                MissingAmount = unpaid.Sum(x => x.Sold - x.Paid),
                PayedAmount = tabBalances.Sum(x => x.Paid)
            });
        }

        return result;
    }

    public async Task<decimal> GetEventMissingAmountAsync(int eventId)
    {
        var tabBalances = await _db.PersonTabs
            .Where(t => t.EventId == eventId)
            .Select(t => new
            {
                Sold = t.Items.Where(i => !i.IsVoided).Sum(i => (decimal?)i.TotalPrice) ?? 0m,
                Paid = t.Payments.Sum(p => (decimal?)p.Amount) ?? 0m
            })
            .ToListAsync();

        return tabBalances
            .Where(x => x.Sold > x.Paid)
            .Sum(x => x.Sold - x.Paid);
    }

    public Task<decimal> GetEventTotalSalesAsync(int eventId)
        => _db.TabItems
            .Where(i => i.PersonTab.EventId == eventId && !i.IsVoided)
            .SumAsync(i => (decimal?)i.TotalPrice)!
            .ContinueWith(t => t.Result ?? 0m);
}

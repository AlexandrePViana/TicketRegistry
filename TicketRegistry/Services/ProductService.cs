using TicketRegistry.Data;
using TicketRegistry.Domain;
using Microsoft.EntityFrameworkCore;

namespace TicketRegistry.Services;

public class ProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Product>> GetAllAsync(bool includeInactive = false)
    {
        IQueryable<Product> query = _db.Products;

        if (!includeInactive)
            query = query.Where(p => p.IsActive);

        return query
            .OrderBy(p => p.Category)
            .ThenBy(p => p.Name)
            .ToListAsync();
    }

    public Task<Product?> GetByIdAsync(int id) =>
        _db.Products.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Product> CreateAsync(string name, decimal price, string? category = null)
    {
        var product = new Product
        {
            Name = name,
            DefaultPrice = price,
            Category = category,
            IsActive = true
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(int id, string name, decimal price, string? category, bool isActive)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
            return;

        product.Name = name;
        product.DefaultPrice = price;
        product.Category = category;
        product.IsActive = isActive;

        await _db.SaveChangesAsync();
    }
}

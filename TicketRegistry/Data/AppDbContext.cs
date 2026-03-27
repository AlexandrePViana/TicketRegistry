using Microsoft.EntityFrameworkCore;
using TicketRegistry.Domain;

namespace TicketRegistry.Data;

public class AppDbContext : DbContext
{
    public DbSet<Event> Events => Set<Event>();
    public DbSet<PersonTab> PersonTabs => Set<PersonTab>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<TabItem> TabItems => Set<TabItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<UserLoginCode> UserLoginCodes => Set<UserLoginCode>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Event>()
            .HasMany(e => e.PersonTabs)
            .WithOne(t => t.Event)
            .HasForeignKey(t => t.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PersonTab>()
            .HasMany(t => t.Items)
            .WithOne(i => i.PersonTab)
            .HasForeignKey(i => i.PersonTabId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PersonTab>()
            .HasMany(t => t.Payments)
            .WithOne(p => p.PersonTab)
            .HasForeignKey(p => p.PersonTabId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Product>()
            .HasMany(p => p.TabItems)
            .WithOne(i => i.Product)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
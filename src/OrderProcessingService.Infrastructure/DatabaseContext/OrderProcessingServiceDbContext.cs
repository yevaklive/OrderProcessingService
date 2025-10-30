using System;
using Microsoft.EntityFrameworkCore;
using OrderProcessingService.Core.Models;

namespace OrderProcessingService.Infrastructure.DatabaseContext;

public class OrderProcessingServiceDbContext(DbContextOptions<OrderProcessingServiceDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers { get; set; }

    public DbSet<Item> Items { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(builder =>
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired();
            builder.HasMany<Order>()
                   .WithOne()
                   .HasForeignKey(o => o.CustomerId)
                   .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Item>(builder =>
        {
            builder.HasKey(i => i.Id);
        });

        modelBuilder.Entity<Order>(builder =>
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Status)
                   .HasConversion<string>();

            builder.HasMany(o => o.OrderItems)
                   .WithOne(oi => oi.Order)
                   .HasForeignKey(oi => oi.OrderId);
        });

        modelBuilder.Entity<OrderItem>(builder =>
        {
            builder.HasKey(oi => new { oi.OrderId, oi.ItemId });

            builder.HasOne(oi => oi.Item)
                   .WithMany()
                   .HasForeignKey(oi => oi.ItemId);
        });
    }
}

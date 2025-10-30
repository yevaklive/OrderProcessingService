using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderProcessingService.Core.Models;
using OrderProcessingService.Infrastructure.DatabaseContext;

public static class DbSeeder
{
    public static void Seed(OrderProcessingServiceDbContext context)
    {
        context.Database.Migrate();

        if (!context.Customers.Any())
        {
            context.Customers.AddRange(
                new Customer { Name = "Customer1" },
                new Customer { Name = "Customer2" }
            );

            context.SaveChanges();
        }

        if (!context.Items.Any())
        {
            context.Items.AddRange(
                new Item { Price = 10, Name = "Item1" },
                new Item { Price = 20, Name = "Item2" }
            );

            context.SaveChanges();
        }
    }
}

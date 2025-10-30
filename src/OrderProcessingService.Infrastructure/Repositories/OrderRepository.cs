using System;
using Microsoft.EntityFrameworkCore;
using OrderProcessingService.Application.Interfaces;
using OrderProcessingService.Core.Models;
using OrderProcessingService.Infrastructure.DatabaseContext;

namespace OrderProcessingService.Infrastructure.Repositories;

public class OrderRepository(OrderProcessingServiceDbContext dbContext) : IOrderRepository
{
    public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await dbContext.Orders.AddAsync(order);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        dbContext.Orders.Update(order);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<Order>> GetAll(CancellationToken cancellationToken = default)
    {
        return await dbContext.Orders
                        .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Item).ToListAsync(cancellationToken: cancellationToken);
    }
}

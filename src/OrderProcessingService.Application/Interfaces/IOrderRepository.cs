using System;
using OrderProcessingService.Core.Models;

namespace OrderProcessingService.Application.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Order order, CancellationToken cancellationToken = default);

    Task UpdateAsync(Order order, CancellationToken cancellationToken = default);

    Task<List<Order>> GetAll(CancellationToken cancellationToken = default);
}

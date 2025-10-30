using OrderProcessingService.Application.Requests;
using OrderProcessingService.Application.Interfaces;
using OrderProcessingService.Core.Enums;
using OrderProcessingService.Core.Models;
using Serilog;

namespace OrderProcessingService.Application.Handlers;

public class CreateProductRequestHandler(IOrderRepository repository, ILogger log) : IMessageHandler<CreateProductRequest>
{
    public async Task HandleAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        log.Information("Started processing CreateProductRequest");
        var order = new Order
        {
            CustomerId = request.CustomerId,
            OrderItems = [.. request.ItemIds.Select(i => new OrderItem { ItemId = i })],
            Status = OrderStatus.Pending
        };

        await repository.AddAsync(order, cancellationToken);

        log.Information("Simulating work!");
        Thread.Sleep(10000);
        log.Information("Work completed!");

        order.Status = OrderStatus.Completed;

        await repository.UpdateAsync(order, cancellationToken);
        log.Information("Ended processing");
    }
}

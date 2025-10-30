using System;
using RabbitMQ.Client.Events;

namespace OrderProcessingService.Infrastructure.Interfaces;

public interface IMessageProcessor
{
    Task TryProcessAsync(object model, BasicDeliverEventArgs eventArgs, CancellationToken cancellationToken = default);
}

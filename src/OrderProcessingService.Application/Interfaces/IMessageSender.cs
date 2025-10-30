using System;

namespace OrderProcessingService.Application.Interfaces;

public interface IMessageSender
{
    Task PublishAsync<T>(string routingKey, T message, CancellationToken cancellationToken = default);
}

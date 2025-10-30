using System;

namespace OrderProcessingService.Application.Interfaces;

public interface IMessageHandler<T>
{
    Task HandleAsync(T request, CancellationToken cancellationToken = default);
}

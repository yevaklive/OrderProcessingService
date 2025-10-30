using System.Runtime.Serialization;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using OrderProcessingService.Application.Requests;
using OrderProcessingService.Application.Interfaces;
using OrderProcessingService.Infrastructure.Exceptions;
using OrderProcessingService.Infrastructure.Interfaces;
using RabbitMQ.Client.Events;

namespace OrderProcessingService.Infrastructure.Messaging;

public class RabbitMqMessageProcessor(IServiceProvider provider) : IMessageProcessor
{
    public async Task TryProcessAsync(object model, BasicDeliverEventArgs eventArgs, CancellationToken cancellationToken = default)
    {
        using var scope = provider.CreateScope();

        var routingKey = eventArgs.RoutingKey;
        switch (routingKey)
        {
            case MessageTypes.OrderCreate:
                await ProcessAs<CreateProductRequest>(eventArgs.Body, scope.ServiceProvider, cancellationToken);
                break;
            default:
                throw new HandlerNotProvidedException(routingKey, "No handler can be found for routing key");
        }
    }

    private async Task ProcessAs<T>(ReadOnlyMemory<byte> body, IServiceProvider scopeProvider, CancellationToken cancellationToken = default)
    {
        var bytesAsString = Encoding.UTF8.GetString(body.ToArray());

        var payload = JsonSerializer.Deserialize<T>(bytesAsString) ?? throw new SerializationException("Deserialized payload is null");

        var handler = scopeProvider.GetService<IMessageHandler<T>>() ?? throw new HandlerNotProvidedException(typeof(T).Name);

        await handler.HandleAsync(payload, cancellationToken);
    }
}

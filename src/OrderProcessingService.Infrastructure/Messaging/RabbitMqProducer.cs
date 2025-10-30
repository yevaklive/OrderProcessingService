using System;
using System.Text.Json;
using Microsoft.Extensions.Options;
using OrderProcessingService.Application.Interfaces;
using OrderProcessingService.Infrastructure.Options;
using RabbitMQ.Client;

namespace OrderProcessingService.Infrastructure.Messaging;

public class RabbitMqProducer(IOptions<RabbitMqOptions> options, RabbitMqClient client) : IMessageSender
{
    private readonly RabbitMqOptions _options = options.Value;

    public async Task PublishAsync<T>(string routingKey, T message, CancellationToken cancellationToken = default)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(message);

        await client.Channel.BasicPublishAsync(exchange: _options.ExchangeName, routingKey: routingKey, mandatory: true, body: body, cancellationToken: cancellationToken);
    }
}

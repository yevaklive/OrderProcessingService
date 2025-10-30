using System.ComponentModel;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using OrderProcessingService.Infrastructure.Interfaces;
using OrderProcessingService.Infrastructure.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Serilog;

namespace OrderProcessingService.Infrastructure.Messaging;

public class RabbitMqConsumer(IOptions<RabbitMqOptions> options, ILogger log, RabbitMqClient client, IMessageProcessor messageProcessor) : BackgroundService
{
    private readonly RabbitMqOptions _options = options.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {

            await client.InitAsync(stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(client.Channel);

            consumer.ReceivedAsync += async (sender, ea) =>
                {
                    try
                    {
                        await messageProcessor.TryProcessAsync(sender, ea, stoppingToken);
                        await client.Channel.BasicAckAsync(ea.DeliveryTag, false, cancellationToken: stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex, "Processing failed");
                        await client.Channel.BasicNackAsync(ea.DeliveryTag, false, requeue: false, cancellationToken: stoppingToken);
                    }
                };

            await client.Channel.BasicConsumeAsync(_options.QueueName, autoAck: false, consumer, cancellationToken: stoppingToken);
        }
        catch (Exception ex)
        {
            log.Error(ex, "Worker failed");
        }
    }
}


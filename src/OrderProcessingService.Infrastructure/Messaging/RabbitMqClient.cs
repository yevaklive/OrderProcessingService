using Microsoft.Extensions.Options;
using OrderProcessingService.Infrastructure.Const;
using OrderProcessingService.Infrastructure.Options;
using Polly.Registry;
using RabbitMQ.Client;
using Serilog;

namespace OrderProcessingService.Infrastructure.Messaging;

public class RabbitMqClient(IOptions<RabbitMqOptions> options, ILogger log, ResiliencePipelineProvider<string> pipelineProvider)
{
    private readonly RabbitMqOptions _options = options.Value;
    private IConnection? _connection;
    private IChannel? _channel;

    public IChannel Channel => _channel ?? throw new InvalidOperationException("Channel not initialized.");

    public async Task InitAsync(CancellationToken cancellationToken = default)
    {
        if (_connection != null && _channel != null) return;

        var pipeline = pipelineProvider.GetPipeline(Resiliance.GenericResiliancePipelineName);

        await pipeline.ExecuteAsync(async token =>
        {
            log.Information("Connecting to RabbitMq");

            var factory = new ConnectionFactory { HostName = _options.HostName };
            _connection = await factory.CreateConnectionAsync(cancellationToken);
            _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

            await _channel.ExchangeDeclareAsync(_options.ExchangeName, ExchangeType.Direct, durable: true, autoDelete: false, cancellationToken: cancellationToken);
            await _channel.QueueDeclareAsync(_options.QueueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);

            foreach (var key in _options.MessageTypes)
            {
                await _channel.QueueBindAsync(_options.QueueName, _options.ExchangeName, key, cancellationToken: cancellationToken);
            }
        }, cancellationToken);
    }
}

using System;

namespace OrderProcessingService.Infrastructure.Options;

public class RabbitMqOptions
{
    public const string SectionName = "RabbitMqOptions";

    public required string HostName { get; set; }

    public required string ExchangeName { get; set; }

    public required string QueueName { get; set; }

    public List<string> MessageTypes { get; set; } = [];
}

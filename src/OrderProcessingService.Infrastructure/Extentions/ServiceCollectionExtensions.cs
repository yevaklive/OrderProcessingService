using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OrderProcessingService.Application.Interfaces;
using OrderProcessingService.Infrastructure.Const;
using OrderProcessingService.Infrastructure.DatabaseContext;
using OrderProcessingService.Infrastructure.Interfaces;
using OrderProcessingService.Infrastructure.Messaging;
using OrderProcessingService.Infrastructure.Options;
using OrderProcessingService.Infrastructure.Repositories;
using Polly;
using Polly.Retry;
using Serilog;
using Serilog.Events;

namespace OrderProcessingService.Infrastructure.Extentions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        serviceCollection.AddRabbitMq(configuration)
                         .AddRepositories(configuration)
                         .AddSerilog()
                         .AddResiliance();

        return serviceCollection;
    }

    private static IServiceCollection AddRabbitMq(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        serviceCollection.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));
        serviceCollection.PostConfigure<RabbitMqOptions>(options =>
            {
                options.MessageTypes = [MessageTypes.OrderCreate];
            });

        serviceCollection.TryAddSingleton<RabbitMqClient>();
        serviceCollection.TryAddSingleton<IMessageProcessor, RabbitMqMessageProcessor>();
        serviceCollection.TryAddSingleton<IMessageSender, RabbitMqProducer>();
        serviceCollection.AddHostedService<RabbitMqConsumer>();

        return serviceCollection;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        var test = configuration.GetConnectionString("PostgresConnectionString");
        serviceCollection.AddDbContext<OrderProcessingServiceDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("PostgresConnectionString")));

        serviceCollection.TryAddScoped<IOrderRepository, OrderRepository>();

        return serviceCollection;
    }

    private static IServiceCollection AddSerilog(this IServiceCollection serviceCollection)
    {
        const string outputTemplate =
                "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message:lj}{NewLine}{Exception}";

        var basePath = AppContext.BaseDirectory;
        var logDirectory = Path.Combine(basePath, "logs");

        Directory.CreateDirectory(logDirectory);

        var logPath = Path.Combine(logDirectory, "ops-.log");

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console(outputTemplate: outputTemplate)
            .WriteTo.File(
                path: logPath,
                outputTemplate: outputTemplate)
            .CreateLogger();

        serviceCollection.AddSingleton(Log.Logger);

        return serviceCollection;
    }

    public static IServiceCollection AddResiliance(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddResiliencePipeline(Resiliance.GenericResiliancePipelineName, pipeline =>
        {
            pipeline.AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 10,
                Delay = TimeSpan.FromSeconds(10),
                BackoffType = DelayBackoffType.Exponential,
                ShouldHandle = new PredicateBuilder()
                    .Handle<Exception>()
            });
        });

        return serviceCollection;
    }
}

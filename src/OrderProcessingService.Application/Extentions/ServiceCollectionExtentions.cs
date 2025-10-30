using Microsoft.Extensions.DependencyInjection;
using OrderProcessingService.Application.Requests;
using OrderProcessingService.Application.Handlers;
using OrderProcessingService.Application.Interfaces;

namespace OrderProcessingService.Application.Extentions;

public static class ServiceCollectionExtentions
{
    public static IServiceCollection AddApplication(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddHandlers();

        return serviceCollection;
    }

    private static IServiceCollection AddHandlers(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IMessageHandler<CreateProductRequest>, CreateProductRequestHandler>();

        return serviceCollection;
    }
}

using OrderProcessingService.Application.Extentions;
using OrderProcessingService.Infrastructure.Const;
using OrderProcessingService.Infrastructure.DatabaseContext;
using OrderProcessingService.Infrastructure.Extentions;
using Polly.Registry;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration)
                    .AddApplication();
builder.Host.UseSerilog();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<OrderProcessingServiceDbContext>();
    var pipelineProvider = services.GetRequiredService<ResiliencePipelineProvider<string>>();

    var pipeline = pipelineProvider.GetPipeline(Resiliance.GenericResiliancePipelineName);

    await pipeline.ExecuteAsync(async token =>
    {
        Log.Logger.Information("Start seeding the database");
        DbSeeder.Seed(db);
    });
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

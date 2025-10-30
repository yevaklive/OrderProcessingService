using Microsoft.AspNetCore.Mvc;
using OrderProcessingService.Application.Requests;
using OrderProcessingService.Application.Interfaces;
using OrderProcessingService.Infrastructure.Messaging;
using Serilog.Context;
using OrderProcessingService.Application.Mappings;

namespace OrderProcessingService.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IMessageSender messageSender, IOrderRepository orderRepository, Serilog.ILogger log) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            log.Information("Received GetAllRequest");

            var orders = await orderRepository.GetAll();

            var orderDtos = orders.Select(OrderMappings.ToDto);

            return Ok(new { Count = orderDtos.Count(), OrderDtos = orderDtos });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
        {
            log.Information("Received CreateProductRequest");

            await messageSender.PublishAsync(MessageTypes.OrderCreate, request);

            return Accepted(new { Message = "Order is being processed" });
        }
    }
}

using System;
using OrderProcessingService.Application.DTO;
using OrderProcessingService.Core.Models;

namespace OrderProcessingService.Application.Mappings;

public static class OrderMappings
{
    public static OrderDto ToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            Status = order.Status.ToString(),
            Items = order.OrderItems?.Select(oi => ItemMappings.ToDto(oi.Item)) ?? []
        };
    }
}

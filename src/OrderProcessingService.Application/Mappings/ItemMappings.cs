using System;
using OrderProcessingService.Application.DTO;
using OrderProcessingService.Core.Models;

namespace OrderProcessingService.Application.Mappings;

public static class ItemMappings
{
    public static ItemDto ToDto(Item item)
    {
        return new ItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Price = item.Price
        };
    }
}

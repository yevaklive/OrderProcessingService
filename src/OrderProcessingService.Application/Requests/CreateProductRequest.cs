using System;

namespace OrderProcessingService.Application.Requests;

public record CreateProductRequest()
{
    public int CustomerId { get; set; }

    public ICollection<int> ItemIds { get; set; } = [];
}

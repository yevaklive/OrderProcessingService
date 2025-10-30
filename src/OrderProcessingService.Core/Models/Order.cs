using OrderProcessingService.Core.Enums;

namespace OrderProcessingService.Core.Models;

public class Order
{
    public int Id { get; set; }

    public int? CustomerId { get; set; }

    public OrderStatus Status { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = [];
}

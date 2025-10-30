namespace OrderProcessingService.Application.DTO;

public record class OrderDto
{
    public int Id { get; set; }

    public int? CustomerId { get; set; }

    public string? Status { get; set; }

    public IEnumerable<ItemDto> Items { get; set; } = [];
}

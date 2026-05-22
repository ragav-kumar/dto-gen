namespace DtoGen.Dtos;

[GenerateDtos]
public class OrderDto
{
    [Lite]
    public string OrderNumber { get; set; } = string.Empty;

    [Lite]
    public int CustomerId { get; set; }

    public decimal TotalAmount { get; set; }

    public string Currency { get; set; } = string.Empty;
}

namespace DtoGen.Dtos;

public sealed class OrderDto
{
    public string OrderNumber { get; set; }
    public int CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; }
}

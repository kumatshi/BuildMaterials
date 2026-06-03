namespace BuildMaterials.Models;

public class OrderLine
{
    public int Id { get; set; }
    public int ParentOrderId { get; set; }
    public int ProductRefId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductTitle { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
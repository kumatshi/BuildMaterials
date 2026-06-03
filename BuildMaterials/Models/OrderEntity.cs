using System.Windows.Documents;

namespace BuildMaterials.Models;

public class OrderEntity
{
    public int Id { get; set; }
    public int Number { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime PickupDeadline { get; set; }
    public int? PickupLocationId { get; set; }
    public string PickupAddressText { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string AccessCode { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public string ItemsSummary { get; set; } = string.Empty;
    public List<OrderLine> OrderLines { get; set; } = [];
}
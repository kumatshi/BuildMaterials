namespace BuildMaterials.Models;

public class ProductItem
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string MeasureUnit { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public string Vendor { get; set; } = string.Empty;
    public string Producer { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public int SalePercent { get; set; }
    public int StockQuantity { get; set; }
    public string Details { get; set; } = string.Empty;
    public string ImageFilename { get; set; } = string.Empty;

    public decimal FinalCost => Cost * (100 - SalePercent) / 100m;
    public bool IsDiscountActive => SalePercent > 12;
}
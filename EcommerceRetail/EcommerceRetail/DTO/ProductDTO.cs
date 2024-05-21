namespace EcommerceRetail.DTO;

public class ProductDTO
{
    public string Name { get; set; }
    public string Reference { get; set; }
    public double UnitPrice { get; set; }
    public string Brand { get; set; }
    public string Category { get; set; }
    public string Description { get; set; }
    public int Size { get; set; }
    public double Weight { get; set; }
    public bool pack { get; set; }
    public double QuantityPack { get; set; }
    public bool Sellable { get; set; }
}
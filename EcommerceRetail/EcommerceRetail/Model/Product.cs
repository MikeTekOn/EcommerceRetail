using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EcommerceRetail.Model;

public class Product
{
    [Key]
    public long Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string Reference { get; set; }
    [Required]
    public double UnitPrice { get; set; }
    public string Brand { get; set; }
    public string Category { get; set; }
    [MaxLength(255)]
    public string Description { get; set; }
    public int Size { get; set; }
    public double Weight { get; set; }
    [DefaultValue(false)]
    public bool pack { get; set; }
    public double QuantityPack { get; set; }
    [DefaultValue(true)]
    public bool Sellable { get; set; }
}
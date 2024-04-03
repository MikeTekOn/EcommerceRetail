using System.ComponentModel.DataAnnotations;
using EcommerceRetail.ValueObject;

namespace EcommerceRetail.Model;

public class PurchaseOrder
{
    [Key]
    public long Id { get; set; }
    [Required]
    public Supplier Supplier { get; set; }
    [Required]
    public Product Product { get; set; }
    [Required]
    public Quantity QuantityOrder { get; set; }
   
    public DateTime CreatDateTime
    {
        get => CreatDateTime;
        set => CreatDateTime = DateTime.Now; 
    }
    
    public string Status { get; set; }
}
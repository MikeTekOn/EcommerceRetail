using System.ComponentModel.DataAnnotations;
using EcommerceRetail.ValueObject;

namespace EcommerceRetail.Model;

public class ItemCar
{
    [Key]
    public  long Id { get; set; }
    [Required]
    public Product Product { get; set; }
    [Required]
    public Quantity Qnt { get; set; }
}
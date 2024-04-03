using System.ComponentModel.DataAnnotations;

namespace EcommerceRetail.Model;

public class CustomerOrder
{
    [Key]
    public long Id { get; set; }
    [Required]
    public string PaymentMethod { get; set; }
    [Required]
    public ShoppingCar Car { get; set; }
    [Required]
    public string DeliveryAddress { get; set; }
}
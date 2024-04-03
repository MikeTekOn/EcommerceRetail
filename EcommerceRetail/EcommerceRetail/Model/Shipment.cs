using System.ComponentModel.DataAnnotations;

namespace EcommerceRetail.Model;

public class Shipment
{
    [Key]
    public long Id { get; set; }
    [Required]
    public CustomerOrder CustomerOrder { get; set; }
    [Required]
    public string DeliveryPartner { get; set; }
    [Required]
    public DateTime DeliveryDateTime { get; set; }
    [Required]
    public string ShipementStatus { get; set; }
}
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EcommerceRetail.Model;

public class ShoppingCar
{
    [Key]
    public long Id { get; set; }
    [Required]
    public Customer Customer{ get; set; }
    [Required]
    public List<ItemCar> listItemCar { get; set; }
    [DefaultValue(true)]
    public bool Status { get; set; }
}
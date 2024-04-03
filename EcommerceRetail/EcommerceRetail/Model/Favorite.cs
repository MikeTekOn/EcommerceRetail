using System.ComponentModel.DataAnnotations;

namespace EcommerceRetail.Model;

public class Favorite
{
    [Key]
    public long Id { get; set; }
    public Customer Customer { get; set; }
    public List<Product> Products { get; set; }
}
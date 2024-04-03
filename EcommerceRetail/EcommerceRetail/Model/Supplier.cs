using System.ComponentModel.DataAnnotations;
using EcommerceRetail.ValueObject;

namespace EcommerceRetail.Model;

public class Supplier
{
    [Key]
    public long Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string Address { get; set; }
    [Required]
    public Phone Phone { get; set; }
    [Required]
    public Email Email { get; set; }
    [Required]
    public NIF Nif { get; set; }
    [Required]
    public List<Product> ListProduct { get; set; }
}
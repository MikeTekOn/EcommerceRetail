using System.ComponentModel.DataAnnotations;
using EcommerceRetail.ValueObject;

namespace EcommerceRetail.Model;

public class Customer
{
    
    [Key]
    public long Id { get; set; }
    [Required]
    public string NameCustomer { get; set; }
    [Required]
    public NIF CustomerNIF { get; set; }
    [Required]
    public string Address { get; set; }
    public DateTime Born { get; set; }
    [Required]
    public string UserName { get; set; }
    [Required]
    public Password Password { get; set; }
    [Required]
    public Phone PhoneCustomer { get; set; }
    [Required]
    public Email EmailCustomer { get; set; }
}
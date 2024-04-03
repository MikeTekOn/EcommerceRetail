using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceRetail.ValueObject;

[ComplexType]
public class NIF
{
    public string CustomerNif { get; set; }

    public NIF(string customerNif)
    {
       
        if (CheckValidNif(customerNif))
        {
            this.CustomerNif = customerNif;
            
        }
        else
        {
            throw new Exception("Invalid Nif");
        }
    }

    /**
     * Check if NIF is valid
     */
    private bool CheckValidNif(string nif)
    {
        if (nif.Length != 9 || string.IsNullOrEmpty(nif))
        {
            return false;
        }
        return true;
    }
}
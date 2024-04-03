using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceRetail.ValueObject;

[ComplexType]
public class Quantity
{
    public double Qnt { get; set; }

    public Quantity(double qnt)
    {
        if (checkQuantityValue(qnt))
        {
            Qnt = qnt;
        }
        else
        {
            throw new Exception("Quantity field need be equal o high than 1");
        }
    }
    
    private bool checkQuantityValue(double qnt)
    {
        return qnt > 0;
    }
}
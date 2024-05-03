using EcommerceRetail.ValueObject;

namespace TestProject;


public class QuantityTest
{
    [SetUp]
    public void Setup()
    {
        
    }

    [Test]
    public void CheckIfQuantityIsZeroValue()
    {
        var ex = Assert.Throws<Exception>(() => new Quantity(0));
        Assert.IsNotEmpty(ex.Message);
    }

    [Test]
    public void CheckIfHighValueThenZero()
    {
        Quantity quantity = new Quantity(5);
        
        Assert.GreaterOrEqual(1,quantity.Qnt);
    }

    [Test]
    public void CheckIfAcceptDecimalValue()
    {
        Quantity quantity = new Quantity(0.1);
        Assert.AreEqual(0.1, quantity.Qnt);
    }
    
    
}
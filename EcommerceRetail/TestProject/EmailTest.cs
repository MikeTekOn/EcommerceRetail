using EcommerceRetail.ValueObject;

namespace TestProject;


public class EmailTest
{
    [SetUp]
    public void Setup()
    {    
        
    }

    [Test]
    public void CheckIfEmailHaveArroba()
    {
        var ex = Assert.Throws<Exception>(() => new Email("test123@service.com"));
        Assert.IsNotEmpty(ex.Message);
    }

    [Test]
    public void CheckIfHaveEmptyValue()
    {
        var ex = Assert.Throws<Exception>(() => new Email(""));
        Assert.IsNotEmpty(ex.Message);
    }
}
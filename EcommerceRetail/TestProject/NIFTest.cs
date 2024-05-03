using EcommerceRetail.ValueObject;

namespace TestProject;


public class NIFTest
{
    [SetUp]
    public void Setup()
    {    
        
    }

    [Test]
    public void CheckIfNifIsValid()
    {
        var ex = Assert.Throws<Exception>(() => new NIF("1258"));
        Assert.IsNotEmpty(ex.Message);
        
    }

    [Test]
    public void CheckNIfIsNullOrEmpty()
    {
        var ex = Assert.Throws<Exception>(() => new NIF(string.Empty));
        Assert.IsNotEmpty(ex.Message);
        
    }

    [Test]
    public void CheckIfEquals()
    {
        NIF nif = new NIF("123456789");
        Assert.AreEqual("123456789", nif.CustomerNif);
    }
    
}
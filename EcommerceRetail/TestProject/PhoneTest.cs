using EcommerceRetail.ValueObject;

namespace TestProject;

public class PhoneTest
{
    [SetUp]
    public void Setup()
    {
        
    }

    [Test]
    public void CheckIfPhoneAreValid()
    {
        var ex = Assert.Throws<Exception>(() =>new Phone(91986));
        Assert.IsNotEmpty(ex.Message);
    }
    
    [Test]
    public void CheckIfCorrect()
    {
        Phone phone = new Phone(919874635);
        Assert.AreEqual(919874635, phone.PhoneNumber);
    }
}
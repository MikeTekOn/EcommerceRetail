using EcommerceRetail.ValueObject;

namespace TestProject;

public class Tests
{
    [SetUp]
    public void Setup()
    {    
        
    }   

    [Test]
    public void CheckIfEquals()
    {
        Password password_test_1 = new Password("12345678910");
        Password password_test_2 = new Password("12345678910");

        Assert.AreEqual(password_test_1.PasswordUser, password_test_2.PasswordUser);
    }

    [Test]
    public void CheckIfPasswordIsValid()
    {
        var ex = Assert.Throws<Exception>(() => new Password("12"));
        Assert.IsNotEmpty(ex.Message);
    }
}
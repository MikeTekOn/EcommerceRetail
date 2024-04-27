using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceRetail.ValueObject;

[ComplexType]
public class Password
{
    public string PasswordUser { get; set; }

    public Password(string passwordUser)
    {
        if (checkPaswordLeng(passwordUser))
        {
            this.PasswordUser = passwordUser;
        }
        else
        {
            throw new Exception("The password"+nameof(passwordUser)+" is invalid. Need least 8 characters");    
        }
    }
    
    private bool checkPaswordLeng(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
        {
            return false;
        }

        return true;
    }
}
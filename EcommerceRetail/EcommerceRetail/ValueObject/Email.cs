using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace EcommerceRetail.ValueObject;

[ComplexType]
public class Email
{
    public string email { get; set; }
    private string Pattern = "";

    public Email(string email)
    {
        if (CheckEmail(email))
        {
            this.email = email;
        }
        else
        {
            throw new Exception("Invalid Email");
        }

        
    }

    private bool CheckEmail(string email)
    { 
        return Regex.IsMatch(email, @"^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$");

    }
}
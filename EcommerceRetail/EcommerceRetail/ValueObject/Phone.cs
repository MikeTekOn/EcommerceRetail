using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace EcommerceRetail.ValueObject;

[ComplexType]
public class Phone
{
    public int PhoneNumber { get; set; }

    public Phone(int phoneNumber)
    {
        if (CheckSize(phoneNumber) && isValidNumberPhone(phoneNumber))
        {
            PhoneNumber = phoneNumber;    
        }
        else
        {
            throw new Exception("Phone number is invalid");
        }

        
    }
    
    
    private bool isValidNumberPhone(int phoneNumber)
    {
        string NumberSting = phoneNumber.ToString();
        return Regex.IsMatch(NumberSting, @"[0-9]$");
    }

    private bool CheckSize(int phoneNumber)
    {
        return phoneNumber.ToString().Length == 9;
    }
}
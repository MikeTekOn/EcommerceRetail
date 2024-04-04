using AutoMapper;
using EcommerceRetail.DTO;
using EcommerceRetail.Model;

namespace EcommerceRetail.AutoMapper;

public class Mapping:Profile
{
    public Mapping()
    {
        CreateMap<Customer, CustomerDTO>().ReverseMap();
    }
}
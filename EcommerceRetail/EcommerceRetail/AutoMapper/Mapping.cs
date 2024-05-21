using AutoMapper;
using EcommerceRetail.DTO;
using EcommerceRetail.Model;

namespace EcommerceRetail.AutoMapper;

public class Mapping:Profile
{
    public Mapping()
    {
        // Mapping for Customer
        CreateMap<Customer, CustomerDTO>()
            .ForMember(des => des.PhoneCustomer,
                opt =>
                    opt.MapFrom(src => src.PhoneCustomer.PhoneNumber))
            .ForMember(dest =>dest.Password,
                opt=>
                    opt.MapFrom(src => src.Password.PasswordUser))
            .ForMember(dest =>dest.CustomerNIF, opt => 
                opt.MapFrom(src =>src.CustomerNIF.CustomerNif))
            .ForMember(dest =>dest.EmailCustomer, opt => 
                opt.MapFrom(src =>src.EmailCustomer.email))
            .ReverseMap();
        
        CreateMap<Customer, CustomerLoginDTO>()
            .ForMember(dest => dest.Password,
                org =>
                    org.MapFrom(src => src.Password.PasswordUser)).ReverseMap();

        // Product Mapping
        CreateMap<Product, ProductDTO>().ReverseMap();
    }
}
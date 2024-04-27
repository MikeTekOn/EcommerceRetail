using AutoMapper;
using EcommerceRetail.DTO;
using EcommerceRetail.Model;
using EcommerceRetail.Repository.InterfaceRepository;
using EcommerceRetail.Service.InterfaceService;

namespace EcommerceRetail.Service.ImplService;

public class CustomerServiceImp:ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;

    public CustomerServiceImp(ICustomerRepository customerRepository, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
    }
    
    public async Task<List<CustomerDTO>> GetAllCustomer()
    {
        return _mapper.Map<List<CustomerDTO>>(await _customerRepository.GetAll());
    }
    
    public async Task<CustomerDTO> GetCustomerById(long Id)
    {
        return _mapper.Map<CustomerDTO>(await _customerRepository.GetById(Id));
    }
    
    public void AddCustomer(CustomerDTO Dto)
    {
        _customerRepository.AddEntity(_mapper.Map<Customer>(Dto));
    }
    
    public void UpdateCustomer(long Id, CustomerDTO Dto)
    {
        Task<Customer> customer = _customerRepository.GetById(Id);
        Customer res = customer.Result;
        Customer aux = _mapper.Map<Customer>(Dto);
        
        res.NameCustomer = aux.NameCustomer;
        res.CustomerNIF.CustomerNif = aux.NameCustomer;
        res.Address = aux.Address;
        res.Born = aux.Born;
        res.UserName = aux.NameCustomer;
        res.Password.PasswordUser = aux.Password.PasswordUser;
        res.PhoneCustomer.PhoneNumber = aux.PhoneCustomer.PhoneNumber;
        res.EmailCustomer.email = aux.EmailCustomer.email;
        
        _customerRepository.UpdateEntity(res);
       
    }

    public void DeleteCustomer(long Id)
    {
        _customerRepository.DeleteEntity(_customerRepository.GetById(Id).Result);
    }
}
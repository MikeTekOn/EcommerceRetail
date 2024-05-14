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
    
    public async Task<CustomerDTO> GetCustomerById(long id)
    {
        return _mapper.Map<CustomerDTO>(await _customerRepository.GetById(id));
    }
    
    public void AddCustomer(CustomerDTO dto)
    {
        _customerRepository.AddEntity(_mapper.Map<Customer>(dto));
    }
    
    public void UpdateCustomer(long id, CustomerDTO dto)
    {
        Task<Customer> customer = _customerRepository.GetById(id);
        Customer res = customer.Result;
        Customer aux = _mapper.Map<Customer>(dto);
        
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

    public void DeleteCustomer(long id)
    {
        _customerRepository.DeleteEntity(_customerRepository.GetById(id).Result);
    }

    public Customer LoginUser(CustomerLoginDTO login)
    {
        return _customerRepository.Login(_mapper.Map<Customer>(login));

    }
}
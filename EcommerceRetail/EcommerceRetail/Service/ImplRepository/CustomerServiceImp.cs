using AutoMapper;
using EcommerceRetail.DTO;
using EcommerceRetail.Model;
using EcommerceRetail.Repository.InterfaceRepository;
using EcommerceRetail.Service.InterfaceRepository;

namespace EcommerceRetail.Service.ImplRepository;

public class CustomerServiceImp:ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;

    public CustomerServiceImp(ICustomerRepository customerRepository, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Get All Customers
    /// </summary>
    /// <returns> List of customers</returns>
    public async Task<List<CustomerDTO>> GetAllCustomer()
    {
        return _mapper.Map<List<CustomerDTO>>(await _customerRepository.GetAll());
    }

    /// <summary>
    /// Return a specific customer
    /// </summary>
    /// <param name="Id"> Id you want get</param>
    /// <returns>The Customer</returns>
    public async Task<CustomerDTO> GetCustomerById(long Id)
    {
        return _mapper.Map<CustomerDTO>(await _customerRepository.GetById(Id));
    }

    /// <summary>
    /// Add new Customer
    /// </summary>
    /// <param name="Dto">Save new Customer</param>
    public void AddCustomer(CustomerDTO Dto)
    {
        _customerRepository.AddEntity(_mapper.Map<Customer>(Dto));
    }

    /// <summary>
    /// Update Customer by id
    /// </summary>
    /// <param name="Id">Id of customer you want update</param>
    /// <param name="Dto">Customer update</param>
    public void UpdateCustomer(long Id, CustomerDTO Dto)
    {
        
        Customer customer = _mapper.Map<Customer>(_customerRepository.GetById(Id));
        customer = _mapper.Map<Customer>(Dto);
        _customerRepository.UpdateEntity(customer);
       
    }

    /// <summary>
    /// Remove Customer
    /// </summary>
    /// <param name="Id">Id of customer to remove</param>
    /// <param name="Dto">Customer to remove</param>
    public void DeleteCustomer(long Id, CustomerDTO Dto)
    {
        Customer customer = _mapper.Map<Customer>(_customerRepository.GetById(Id));
        customer = _mapper.Map<Customer>(Dto);
        _customerRepository.DeleteEntity(customer);
    }
}
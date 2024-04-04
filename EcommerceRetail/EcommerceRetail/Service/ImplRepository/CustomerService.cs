using AutoMapper;
using EcommerceRetail.DTO;
using EcommerceRetail.Model;
using EcommerceRetail.Repository.InterfaceRepository;
using EcommerceRetail.Service.InterfaceRepository;

namespace EcommerceRetail.Service.ImplRepository;

/// <summary>
/// This class implement in generic way the service 
/// </summary>
public class CustomerService:ICustomerService
{

    private readonly IRepository<Customer> _repository;
    private readonly IMapper _mapper;

    public CustomerService(IRepository<Customer> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }


    public async Task<List<CustomerDTO>> GetAll()
    {
        throw new NotImplementedException();
    }

    public async Task<CustomerDTO> GetById(long Id)
    {
        throw new NotImplementedException();
    }

    public void AddEntity(CustomerDTO dto)
    {
        throw new NotImplementedException();
    }

    public void UpdateEntity(long Id, CustomerDTO dto)
    {
        throw new NotImplementedException();
    }

    public void DeleteEntity(long Id, CustomerDTO dto)
    {
        throw new NotImplementedException();
    }
}
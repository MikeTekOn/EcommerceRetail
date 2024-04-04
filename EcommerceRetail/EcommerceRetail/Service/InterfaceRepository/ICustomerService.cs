using EcommerceRetail.DTO;

namespace EcommerceRetail.Service.InterfaceRepository;

public interface ICustomerService
{
    public  Task<List<CustomerDTO>> GetAllCustomer();
    public Task<CustomerDTO> GetCustomerById(long Id);
    public void AddCustomer(CustomerDTO Dto);
    public void UpdateCustomer(long Id, CustomerDTO Dto);
    public void DeleteCustomer(long Id, CustomerDTO Dto);
}
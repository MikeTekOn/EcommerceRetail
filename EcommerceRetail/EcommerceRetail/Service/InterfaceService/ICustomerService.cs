using EcommerceRetail.DTO;
using EcommerceRetail.Model;

namespace EcommerceRetail.Service.InterfaceService;

public interface ICustomerService
{
    /// <summary>
    /// Get All Customers
    /// </summary>
    /// <returns> List of customers</returns>
    public  Task<List<CustomerDTO>> GetAllCustomer();
    
    /// <summary>
    /// Return a specific customer
    /// </summary>
    /// <param name="Id"> Id you want get</param>
    /// <returns>The Customer</returns>
    public Task<CustomerDTO> GetCustomerById(long Id);
    
    /// <summary>
    /// Add new Customer
    /// </summary>
    /// <param name="Dto">Save new Customer</param>
    public void AddCustomer(CustomerDTO Dto);
    
    /// <summary>
    /// Update Customer by id
    /// </summary>
    /// <param name="Id">Id of customer you want update</param>
    /// <param name="Dto">Customer update</param>
    public void UpdateCustomer(long Id, CustomerDTO Dto);
    
    /// <summary>
    /// Remove Customer
    /// </summary>
    /// <param name="Id">Id of customer to remove</param>
    public void DeleteCustomer(long Id);

    /// <summary>
    /// Method to login
    /// </summary>
    /// <param name="loging">Credencial for login</param>
    /// <returns>Customer</returns>
    public Customer LoginUser(CustomerLoginDTO loging);

}
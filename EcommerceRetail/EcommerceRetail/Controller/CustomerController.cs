using EcommerceRetail.DTO;
using EcommerceRetail.Service.InterfaceRepository;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceRetail.Controller;

[ApiController]
public class CustomerController:ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    /// <summary>
    /// Get All customers
    /// </summary>
    /// <returns>List of customers</returns>
    [HttpGet]
    [Route("/getAllCustomers")]
    public async Task<ActionResult<List<CustomerDTO>>> GetAllCustomers()
    {
        return await _customerService.GetAllCustomer();
    }
    
    /// <summary>
    /// Add new Customer
    /// </summary>
    /// <param name="customerDto">Entity to add</param>
    [HttpPost]
    [Route("/createNewCustomer")]
    public  void AddNewCustomer(CustomerDTO customerDto)
    {
         _customerService.AddCustomer(customerDto);
    }
}
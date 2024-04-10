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
    /// End point to get All customers
    /// </summary>
    /// <returns>List of customers</returns>
    [HttpGet]
    [Route("/getAllCustomers")]
    public async Task<ActionResult<List<CustomerDTO>>> GetAllCustomers()
    {
        return await _customerService.GetAllCustomer();
    }
    
    /// <summary>
    ///  End point to get Customer by Id
    /// </summary>
    /// <param name="Id"></param>
    /// <returns></returns>
    [HttpGet]
    [Route("getCustomer/{Id}")]
    public async Task<ActionResult<CustomerDTO>> GetCustomerById(long Id)
    {
        return await _customerService.GetCustomerById(Id);
    }
    
    /// <summary>
    /// End point to add new Customer
    /// </summary>
    /// <param name="customerDto">Entity to add</param>
    [HttpPost]
    [Route("/createNewCustomer")]
    public  void AddNewCustomer(CustomerDTO customerDto)
    {
         _customerService.AddCustomer(customerDto);
    }
    
    /// <summary>
    ///  End point to update customer
    /// </summary>
    /// <param name="Id"></param>
    /// <param name="customerDto"></param>
    [HttpPut]
    [Route("/updateCustomer/{Id}")]
    public void UpdateCustomer(long  Id, CustomerDTO customerDto)
    {
        _customerService.UpdateCustomer(Id, customerDto);
    }
    
    /// <summary>
    /// End point to remove customer
    /// </summary>
    /// <param name="Id">Id of customer</param>
    [HttpDelete]
    [Route("/removerCustomer/{Id}")]
    public void DeleteCustomer(long  Id)
    {
        _customerService.DeleteCustomer(Id);
    }
}
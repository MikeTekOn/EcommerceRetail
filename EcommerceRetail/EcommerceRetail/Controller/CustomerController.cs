using EcommerceRetail.DTO;
using EcommerceRetail.Service.InterfaceService;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceRetail.Controller;

/// <summary>
/// Class Controller
/// </summary>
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
    /// <param name="Id">Id of customer to get it</param>
    /// <returns></returns>
    [HttpGet]
    [Route("getCustomer/{Id}")]
    public async Task<ActionResult<CustomerDTO>> GetCustomerById(long Id)
    {
        return await _customerService.GetCustomerById(Id) ;
        Ok();
    }
    
    /// <summary>
    /// End point to add new Customer
    /// </summary>
    /// <param name="customerDto">Entity to add</param>
    [HttpPost]
    [Route("/createNewCustomer")]
    public  void AddNewCustomer([FromBody] CustomerDTO customerDto)
    {
         _customerService.AddCustomer(customerDto);
         Ok();
    }
    
    /// <summary>
    ///  End point to update customer
    /// </summary>
    /// <param name="Id">ID of record you want update</param>
    /// <param name="customerDto">Set of value to update</param>
    [HttpPut]
    [Route("/updateCustomer/{Id}")]
    public void UpdateCustomer(long  Id,[FromBody] CustomerDTO customerDto)
    {
        _customerService.UpdateCustomer(Id, customerDto);
        Ok();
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
        Ok();
    }
}
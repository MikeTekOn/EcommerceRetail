using EcommerceRetail.DTO;
using EcommerceRetail.Model;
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
    /// <param name="id">Id of customer to get it</param>
    /// <returns></returns>
    [HttpGet]
    [Route("getCustomer/{Id}")]
    public async Task<ActionResult<CustomerDTO>> GetCustomerById(long id)
    {
        return await _customerService.GetCustomerById(id) ;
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
    /// <param name="id">ID of record you want update</param>
    /// <param name="customerDto">Set of value to update</param>
    [HttpPut]
    [Route("/updateCustomer/{id}")]
    public void UpdateCustomer(long  id,[FromBody] CustomerDTO customerDto)
    {
        _customerService.UpdateCustomer(id, customerDto);
        Ok();
    }
    
    /// <summary>
    /// End point to remove customer
    /// </summary>
    /// <param name="id">id of customer</param>
    [HttpDelete]
    [Route("/removerCustomer/{id}")]
    public void DeleteCustomer(long  id)
    {
        _customerService.DeleteCustomer(id);
        Ok();
    }

    /// <summary>
    /// Endpoint to make login 
    /// </summary>
    /// <param name="dto">Credentials of user</param>
    [HttpGet]
    [Route("/login")]
    public void Loging([FromBody] CustomerLoginDTO dto)
    {
        Customer customer = _customerService.LoginUser(dto);
        if ( customer != null)
        {
            HttpContext.Session.SetString("Login", customer.UserName);
            Ok();
        }
        else
        {
            NotFound();
        }
        
    }
}
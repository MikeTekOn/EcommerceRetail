using EcommerceRetail.Model;

namespace EcommerceRetail.Repository.InterfaceRepository;

public interface ICustomerRepository:IRepository<Customer>
{
    public Customer Login(Customer customer);
}
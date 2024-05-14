using EcommerceRetail.Model;
using EcommerceRetail.Repository.InterfaceRepository;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRetail.Repository.ImplRepository;

public class CustomerRepositoryImp:GenericRepository<Customer>, ICustomerRepository
{
    private readonly AppContextDb _context;

    public CustomerRepositoryImp(AppContextDb appContext, AppContextDb context) : base(appContext)
    {
        _context = context;
    }

    public Customer Login(Customer customer)
    {
        return _context.Customers.Where(u => u.UserName.Equals(customer.UserName)
            && u.Password.PasswordUser.Equals(customer.Password.PasswordUser))
               .FirstOrDefaultAsync().Result;
    }
}
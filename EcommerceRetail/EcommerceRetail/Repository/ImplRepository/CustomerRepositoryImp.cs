using EcommerceRetail.Model;
using EcommerceRetail.Repository.InterfaceRepository;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRetail.Repository.ImplRepository;

public class CustomerRepositoryImp:GenericRepository<Customer>, ICustomerRepository
{
    private readonly DbSet<Customer> _obj;
    private readonly AppContextDb _context;

    public CustomerRepositoryImp(AppContextDb appContext, DbSet<Customer> obj, AppContextDb context) : base(appContext)
    {
        _obj = obj;
        _context = context;
    }
}
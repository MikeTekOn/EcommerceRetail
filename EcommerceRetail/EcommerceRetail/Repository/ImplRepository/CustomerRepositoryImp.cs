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
}
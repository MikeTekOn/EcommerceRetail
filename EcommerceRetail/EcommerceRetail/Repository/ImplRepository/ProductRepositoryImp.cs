using EcommerceRetail.Model;
using EcommerceRetail.Repository.InterfaceRepository;

namespace EcommerceRetail.Repository.ImplRepository;

public class ProductRepositoryImp:GenericRepository<Product>, IProductRepository
{
    private readonly AppContextDb _context;

    public ProductRepositoryImp(AppContextDb appContext) : base(appContext)
    {
        _context = appContext;
    }

    public void ChangeSellableProduct(long id, bool status)
    {
        throw new NotImplementedException();
    }
}
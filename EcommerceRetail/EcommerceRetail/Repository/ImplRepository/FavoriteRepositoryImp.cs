using EcommerceRetail.Model;
using EcommerceRetail.Repository.InterfaceRepository;

namespace EcommerceRetail.Repository.ImplRepository;

public class FavoriteRepositoryImp:GenericRepository<Favorite>, IFavoriteRepository
{
    private readonly AppContextDb _context;

    public FavoriteRepositoryImp(AppContextDb context) : base(context)
    {
        _context = context;
    }
}
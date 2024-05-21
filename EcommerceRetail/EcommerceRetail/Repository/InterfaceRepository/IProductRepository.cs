using EcommerceRetail.Model;

namespace EcommerceRetail.Repository.InterfaceRepository;

public interface IProductRepository:IRepository<Product>
{
    /// <summary>
    /// Update status value
    /// </summary>
    /// <param name="id">id of product</param>
    /// <param name="status">values status to change</param>
    public void ChangeSellableProduct(long id, bool status);
}
using EcommerceRetail.DTO;

namespace EcommerceRetail.Service.InterfaceService;

public interface IProductService
{
    /// <summary>
    /// Get all products
    /// </summary>
    /// <returns>List of product</returns>
    public Task<List<ProductDTO>> GetAllProduct();
    /// <summary>
    /// Get product by id
    /// </summary>
    /// <param name="id">id of product</param>
    /// <returns>Product</returns>
    public Task<ProductDTO> GetProductById(long id);
    /// <summary>
    /// Add new product
    /// </summary>
    /// <param name="dto">Product to add</param>
    public void CreateNewProduct(ProductDTO dto);
    /// <summary>
    /// Update of product
    /// </summary>
    /// <param name="id">id of product to change</param>
    /// <param name="dto">Data to change of Product</param>
    public void UpdateProduct(long id, ProductDTO dto);
    /// <summary>
    /// Change status of product
    /// </summary>
    /// <param name="id">id of product to change</param>
    /// <param name="status">Status to change</param>
    public void UpdateSellableStatus(long id, bool status);
}
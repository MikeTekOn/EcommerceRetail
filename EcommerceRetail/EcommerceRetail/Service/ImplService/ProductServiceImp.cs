using AutoMapper;
using EcommerceRetail.DTO;
using EcommerceRetail.Model;
using EcommerceRetail.Repository.InterfaceRepository;
using EcommerceRetail.Service.InterfaceService;

namespace EcommerceRetail.Service.ImplService;

public class ProductServiceImp : IProductService
{
    private readonly IMapper _mapper;
    private readonly IProductRepository _productRepository;

    public ProductServiceImp(IMapper mapper, IProductRepository productRepository)
    {
        _mapper = mapper;
        _productRepository = productRepository;
    }

    public async Task<List<ProductDTO>> GetAllProduct()
    {
        return _mapper.Map<List<ProductDTO>>(await _productRepository.GetAll());
    }

    public async Task<ProductDTO> GetProductById(long id)
    {
        return _mapper.Map<ProductDTO>(await _productRepository.GetById(id));
    }

    public void CreateNewProduct(ProductDTO dto)
    {
        _productRepository.AddEntity(_mapper.Map<Product>(dto));
    }

    public void UpdateProduct(long id, ProductDTO dto)
    {
        Product product = _productRepository.GetById(id).Result;

        // Update values
        product.Name = dto.Name;
        product.Reference = dto.Reference;
        product.UnitPrice = dto.UnitPrice;
        product.Brand = dto.Brand;
        product.Category = dto.Category;
        product.Description = dto.Description;
        product.Size = dto.Size;
        product.Weight = dto.Weight;
        product.pack = dto.pack;
        product.QuantityPack = dto.QuantityPack;
        product.Sellable = dto.Sellable;
        
        _productRepository.UpdateEntity(product);
    }

    public void UpdateSellableStatus(long id, bool status)
    {
        Product product = _productRepository.GetById(id).Result;

        product.Sellable = status;
        _productRepository.UpdateEntity(product);
        
    }
}
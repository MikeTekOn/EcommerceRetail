using EcommerceRetail.DTO;
using EcommerceRetail.Service.InterfaceService;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceRetail.Controller;

[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [Route("/allProducts")]
    public async Task<ActionResult<List<ProductDTO>>> GetAllProduct()
    {
        return await _productService.GetAllProduct();
    }

    [HttpGet]
    [Route("/getProductById/{id}")]
    public async Task<ActionResult<ProductDTO>> GetById(long id)
    {
        return await _productService.GetProductById(id);
    }

    [HttpPost]
    [Route("/newProduct")]
    public void AddNewProduct([FromBody] ProductDTO dto)
    {
        _productService.CreateNewProduct(dto);
    }

    [HttpPut]
    [Route("/updateProduct/{id}")]
    public void UpdateProduct(long id, [FromBody] ProductDTO dto)
    {
        _productService.UpdateProduct(id, dto);
    }

    [HttpPut]
    [Route("/updateProductSellableStatus/{id}")]
    public void UpdateSellableStatus(long id, [FromBody] ProductDTO dto)
    {
        _productService.UpdateSellableStatus(id, dto.Sellable);
    }
}
using Microsoft.AspNetCore.Mvc;
using WebService.Domain.Models;
using WebService.Domain.Requests;
using WebService.Services;

namespace WebService.Controllers;

[ApiController]
[Route("/api/products")]
public class ProductController(IProductService productService) : ControllerBase
{
    private readonly IProductService _productService = productService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<Product>>> ListProducts(CancellationToken cancellationToken)
    {
        var products = await _productService.GetListProducts(cancellationToken);
        return Ok(products);
    }

    [HttpPost]
    public async Task<ActionResult> AddProduct([FromBody] ProductRequest productRequest, CancellationToken cancellationToken)
    {
        var productId = await _productService.AddProduct(productRequest, cancellationToken);
        return Ok(new { productId });
    }

    [HttpPut("{productId:int}")]
    public async Task<ActionResult> UpdateProduct([FromRoute] int productId, [FromBody] ProductRequest productRequest, CancellationToken cancellationToken)
    {
        await _productService.UpdateProduct(productId, productRequest, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{productId:int}")]
    public async Task<ActionResult> DeleteProduct([FromRoute] int productId, CancellationToken cancellationToken)
    {
        await _productService.DeleteProduct(productId, cancellationToken);
        return NoContent();
    }
}
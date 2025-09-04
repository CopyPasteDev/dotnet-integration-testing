using WebService.Domain.Exceptions;
using WebService.Domain.Models;
using WebService.Domain.Requests;
using WebService.Infrastructure.Repositories;

namespace WebService.Services;

public class ProductService(IProductRepository productRepository) : IProductService
{
    private readonly IProductRepository _productRepository = productRepository;

    public Task<IReadOnlyCollection<Product>> GetListProducts(CancellationToken cancellationToken) => 
        _productRepository.GetAll(cancellationToken);

    public Task<int> AddProduct(ProductRequest productRequest, CancellationToken cancellationToken)
    {
        Product product = new()
        {
            Code = productRequest.Code,
            Description = productRequest.Description,
            Price = productRequest.Price,
            StockQuantity = productRequest.StockQuantity
        };
        
        return _productRepository.AddProduct(product, cancellationToken);
    }

    public async Task UpdateProduct(int productId, ProductRequest productRequest, CancellationToken cancellationToken)
    {
        var product = await _productRepository.FindById(productId, cancellationToken);
        
        if (product == null)
            throw new BusinessException(BrokenRules.ProductNotFound);
        
        product.Code = productRequest.Code;
        product.Description = productRequest.Description;
        product.Price = productRequest.Price;
        product.StockQuantity = productRequest.StockQuantity;
        
        await _productRepository.Update(product, cancellationToken);
    }

    public Task DeleteProduct(int productId, CancellationToken cancellationToken) => 
        _productRepository.DeleteById(productId, cancellationToken);
}
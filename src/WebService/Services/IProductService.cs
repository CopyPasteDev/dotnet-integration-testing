using Microsoft.AspNetCore.Mvc;
using WebService.Domain.Models;
using WebService.Domain.Requests;

namespace WebService.Services;

public interface IProductService
{
    Task<IReadOnlyCollection<Product>> GetListProducts(CancellationToken cancellationToken);
    Task<int> AddProduct(ProductRequest productRequest, CancellationToken cancellationToken);
    Task UpdateProduct(int productId, ProductRequest productRequest, CancellationToken cancellationToken);
    Task DeleteProduct(int productId, CancellationToken cancellationToken);
}
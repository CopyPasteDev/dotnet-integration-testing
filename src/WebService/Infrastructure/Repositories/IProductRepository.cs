using Microsoft.AspNetCore.Mvc;
using WebService.Domain.Models;

namespace WebService.Infrastructure.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyCollection<Product>> GetAll(CancellationToken cancellationToken);
    Task<int> AddProduct(Product product, CancellationToken cancellationToken);
    ValueTask<Product?> FindById(int productId, CancellationToken cancellationToken);
    Task Update(Product product, CancellationToken cancellationToken);
    Task DeleteById(int productId, CancellationToken cancellationToken);
}
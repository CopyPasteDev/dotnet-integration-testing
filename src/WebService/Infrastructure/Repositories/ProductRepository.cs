using Microsoft.EntityFrameworkCore;
using WebService.Domain.Models;
using WebService.Infrastructure.Data;

namespace WebService.Infrastructure.Repositories;

public class ProductRepository(WarehouseDbContext dbContext) : IProductRepository
{
    private readonly WarehouseDbContext _dbContext = dbContext;

    public async Task<IReadOnlyCollection<Product>> GetAll(CancellationToken cancellationToken) =>
        await _dbContext.Products.ToListAsync(cancellationToken);

    public async Task<int> AddProduct(Product product, CancellationToken cancellationToken)
    {
        await _dbContext.Products.AddAsync(product, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return product.Id;
    }

    public ValueTask<Product?> FindById(int productId, CancellationToken cancellationToken) => 
        _dbContext.Products.FindAsync([productId], cancellationToken);

    public Task Update(Product product, CancellationToken cancellationToken)
    {
        _dbContext.Products.Update(product);
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteById(int productId, CancellationToken cancellationToken)
    {
        return _dbContext.Products
            .Where(product => product.Id == productId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
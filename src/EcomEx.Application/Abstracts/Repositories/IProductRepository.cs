using EcomEx.Domain.Products;

namespace EcomEx.Application.Abstracts.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(ProductId id);

    Task AddAsync(Product product);
}

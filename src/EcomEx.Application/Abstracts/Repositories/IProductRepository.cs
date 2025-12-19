using EcomEx.Domain.Products;

namespace EcomEx.Application.Abstracts.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id);

    Task AddAsync(Product product);
}

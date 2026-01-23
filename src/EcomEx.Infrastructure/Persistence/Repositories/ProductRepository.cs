using EcomEx.Application.Abstracts.Repositories;
using EcomEx.Domain.Products;
using EcomEx.Shared.Infrastructure.Repository;

namespace EcomEx.Infrastructure.Persistence.Repositories;

public class ProductRepository(ApplicationDbContext context)
    : BaseRepository<Product, ProductId, ApplicationDbContext>(context), IProductRepository
{
}
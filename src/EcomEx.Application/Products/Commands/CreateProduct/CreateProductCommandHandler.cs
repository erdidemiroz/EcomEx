using EcomEx.Application.Abstracts.Repositories;
using EcomEx.Domain.Products;
using EcomEx.Shared.Infrastructure.UnitOfWork;
using MediatR;

namespace EcomEx.Application.Products.Commands.CreateProduct;

public class CreateProductCommandHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var productId = ProductId.New();
        var categoryId = new CategoryId(request.CategoryId);

        var product = new Product(
            productId,
            request.Name,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.Sku,
            categoryId);

        await productRepository.AddAsync(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Id.Value;
    }
}
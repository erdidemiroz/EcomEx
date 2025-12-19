using AutoMapper;
using EcomEx.Application.Abstracts.Repositories;
using EcomEx.Domain.Products;
using EcomEx.Shared.Infrastructure.UnitOfWork;
using MediatR;

namespace EcomEx.Application.Products.Commands.CreateProduct;

public class CreateProductCommandHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = mapper.Map<Product>(request);
        await productRepository.AddAsync(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
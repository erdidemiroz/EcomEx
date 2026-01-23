using EcomEx.Shared.Infrastructure.UnitOfWork;
using MediatR;

namespace EcomEx.Application.Common.Behaviors;

public class TransactionBehavior<TRequest, TResponse>(
    IUnitOfWork unitOfWork)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!typeof(TRequest).Name.EndsWith("Command"))
             return await next(cancellationToken);
        
        try
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            var response = await next(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);

            return response;
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

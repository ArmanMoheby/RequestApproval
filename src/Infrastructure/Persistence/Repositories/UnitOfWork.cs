
using RequestApproval.Application.Contracts;
using RequestApproval.Application.Contracts.Repositories;

namespace RequestApproval.Infrastructure.Persistence.Repositories;

internal sealed class UnitOfWork(
    IAppDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
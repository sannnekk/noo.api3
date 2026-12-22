namespace Noo.Api.Core.DataAbstraction.Db;

public interface IUnitOfWork : IDisposable
{
    NooDbContext Context { get; }


    Task<int> CommitAsync(CancellationToken cancellationToken = default);

    void Rollback();
}

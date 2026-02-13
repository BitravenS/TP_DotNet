using System;
using System.Threading.Tasks;
namespace AssetStore.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IItemRepository Items { get; }
        IMemberRepository Members { get; }
        IGenreRepository Genres { get; }
        IMembershipTypeRepository MembershipTypes { get; }
        Task<bool> SaveAsync();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}

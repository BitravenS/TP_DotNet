using Microsoft.EntityFrameworkCore.Storage;
using AssetStore.Data;
using System;
using System.Threading.Tasks;
namespace AssetStore.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;
        private IItemRepository? _movieRepository;
        private IMemberRepository? _customerRepository;
        private IGenreRepository? _genreRepository;
        private IMembershipTypeRepository? _membershipTypeRepository;
        public IItemRepository Items => _movieRepository ??= new ItemRepository(_context);
        public IMemberRepository Members => _customerRepository ??= new MemberRepository(_context);
        public IGenreRepository Genres => _genreRepository ??= new GenreRepository(_context);
        public IMembershipTypeRepository MembershipTypes => _membershipTypeRepository ??= new MembershipTypeRepository(_context);
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> SaveAsync()
        {
            try
            {
                var result = await _context.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }
        public async Task CommitAsync()
        {
            try
            {
                await SaveAsync();
                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                }
            }
            catch
            {
                await RollbackAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                }
                _transaction = null;
            }
        }
        public async Task RollbackAsync()
        {
            try
            {
                if (_transaction != null)
                {
                    await _transaction.RollbackAsync();
                }
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                }
                _transaction = null;
            }
        }
        public void Dispose()
        {
            _transaction?.Dispose();
            _context?.Dispose();
        }
    }
}

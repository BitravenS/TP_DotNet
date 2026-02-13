using AssetStore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace AssetStore.Repositories
{
    public interface IGenreRepository : IGenericRepository<Genre>
    {
        Task<List<Genre>> GetAllGenresWithItemsAsync();
        Task<Genre> GetGenreWithMostItemsAsync();
        Task<List<Genre>> GetTopGenresWithMostItemsAsync(int count);
    }
}

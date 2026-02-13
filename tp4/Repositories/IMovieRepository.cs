using AssetStore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace AssetStore.Repositories
{
    public interface IItemRepository : IGenericRepository<Item>
    {
        Task<List<Item>> GetAllItemsWithGenreAsync();
        Task<List<Item>> GetItemsByGenreAsync(int genreId);
        Task<List<Item>> GetItemsWithStockAsync();
        Task<List<Item>> SearchItemsAsync(string searchTerm);
        Task<List<Item>> GetItemsSortedByReleaseDateAsync();
    }
}

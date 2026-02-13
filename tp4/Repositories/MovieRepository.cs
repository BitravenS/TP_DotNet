using Microsoft.EntityFrameworkCore;
using AssetStore.Data;
using AssetStore.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace AssetStore.Repositories
{
    public class ItemRepository : GenericRepository<Item>, IItemRepository
    {
        private readonly ApplicationDbContext _context;
        public ItemRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<Item>> GetAllItemsWithGenreAsync()
        {
            return await _context.Items
                .Include(m => m.Genre)
                .ToListAsync();
        }
        public async Task<List<Item>> GetItemsByGenreAsync(int genreId)
        {
            return await _context.Items
                .Include(m => m.Genre)
                .Where(m => m.GenreId == genreId)
                .ToListAsync();
        }
        public async Task<List<Item>> GetItemsWithStockAsync()
        {
            return await _context.Items
                .Include(m => m.Genre)
                .Where(m => m.Stock > 0)
                .ToListAsync();
        }
        public async Task<List<Item>> SearchItemsAsync(string searchTerm)
        {
            return await _context.Items
                .Include(m => m.Genre)
                .Where(m => m.Title.Contains(searchTerm) || m.Description.Contains(searchTerm))
                .ToListAsync();
        }
        public async Task<List<Item>> GetItemsSortedByReleaseDateAsync()
        {
            return await _context.Items
                .Include(m => m.Genre)
                .OrderBy(m => m.ReleaseDate)
                .ThenBy(m => m.Title)
                .ToListAsync();
        }
    }
}

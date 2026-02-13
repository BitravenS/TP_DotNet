using Microsoft.EntityFrameworkCore;
using AssetStore.Data;
using AssetStore.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace AssetStore.Repositories
{
    public class GenreRepository : GenericRepository<Genre>, IGenreRepository
    {
        private readonly ApplicationDbContext _context;
        public GenreRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<Genre>> GetAllGenresWithItemsAsync()
        {
            return await _context.Genres
                .Include(g => g.Items)
                .ToListAsync();
        }
        public async Task<Genre> GetGenreWithMostItemsAsync()
        {
            return await _context.Genres
                .Include(g => g.Items)
                .OrderByDescending(g => g.Items.Count())
                .FirstOrDefaultAsync();
        }
        public async Task<List<Genre>> GetTopGenresWithMostItemsAsync(int count)
        {
            return await _context.Genres
                .Include(g => g.Items)
                .OrderByDescending(g => g.Items.Count())
                .Take(count)
                .ToListAsync();
        }
    }
}

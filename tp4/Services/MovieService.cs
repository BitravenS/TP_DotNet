using Microsoft.EntityFrameworkCore;
using AssetStore.Data;
using AssetStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace AssetStore.Services
{
    public class ItemService : IItemService
    {
        private readonly ApplicationDbContext _context;
        public ItemService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<ItemServiceDTO>> GetActionItemsWithStockAsync()
        {
            var movies = await _context.Items
                .Include(m => m.Genre)
                .Where(m => m.Genre.Name == "Action" && m.Stock > 0)
                .Select(m => new ItemServiceDTO
                {
                    Id = m.Id,
                    Title = m.Title,
                    Description = m.Description,
                    ReleaseDate = m.ReleaseDate,
                    Duration = m.Duration,
                    Rating = m.Rating,
                    GenreId = m.GenreId,
                    GenreName = m.Genre.Name,
                    ImageFile = m.ImageFile,
                    Stock = m.Stock
                })
                .ToListAsync();
            return movies;
        }
        public async Task<List<ItemServiceDTO>> GetItemsSortedByReleaseDateAndTitleAsync()
        {
            var movies = await _context.Items
                .Include(m => m.Genre)
                .OrderBy(m => m.ReleaseDate)
                .ThenBy(m => m.Title)
                .Select(m => new ItemServiceDTO
                {
                    Id = m.Id,
                    Title = m.Title,
                    Description = m.Description,
                    ReleaseDate = m.ReleaseDate,
                    Duration = m.Duration,
                    Rating = m.Rating,
                    GenreId = m.GenreId,
                    GenreName = m.Genre.Name,
                    ImageFile = m.ImageFile,
                    Stock = m.Stock
                })
                .ToListAsync();
            return movies;
        }
        public async Task<int> GetTotalItemCountAsync()
        {
            var count = await _context.Items.CountAsync();
            return count;
        }
        public async Task<List<MemberServiceDTO>> GetSubscribedMembersWithHighDiscountAsync()
        {
            var customers = await _context.Members
                .Include(c => c.MembershipType)
                .Where(c => c.IsSubscribedToNewsletter && c.MembershipType.DiscountRate > 10)
                .Select(c => new MemberServiceDTO
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    Phone = c.Phone,
                    MembershipTypeId = c.MembershipTypeId,
                    MembershipTypeName = c.MembershipType.Name,
                    DiscountRate = c.MembershipType.DiscountRate,
                    RegistrationDate = c.RegistrationDate,
                    IsSubscribedToNewsletter = c.IsSubscribedToNewsletter
                })
                .ToListAsync();
            return customers;
        }
        public async Task<List<ItemGenreDTO>> GetItemsWithGenresAsync()
        {
            var moviesWithGenres = await _context.Items
                .Include(m => m.Genre)
                .Select(m => new ItemGenreDTO
                {
                    ItemId = m.Id,
                    ItemTitle = m.Title,
                    GenreName = m.Genre.Name,
                    Display = m.Title + " - " + m.Genre.Name
                })
                .ToListAsync();
            return moviesWithGenres;
        }
        public async Task<List<GenreCountDTO>> GetTop3GenresWithMostItemsAsync()
        {
            var topGenres = await _context.Genres
                .AsNoTracking()
                .Select(g => new GenreCountDTO
                {
                    GenreId = g.Id,
                    GenreName = g.Name,
                    ItemCount = g.Items.Count()
                })
                .OrderByDescending(g => g.ItemCount)
                .Take(3)
                .ToListAsync();
            return topGenres;
        }
    }
}

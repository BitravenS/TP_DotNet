using TP2.Models;
using TP2.Repositories;
namespace TP2.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;
        public GenreService(IGenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }
        public async Task<IEnumerable<Genre>> GetAllGenresAsync()
        {
            return await _genreRepository.GetAllAsync();
        }
        public async Task<Genre?> GetGenreByIdAsync(int id)
        {
            return await _genreRepository.GetByIdAsync(id);
        }
        public async Task<Genre> CreateGenreAsync(Genre genre)
        {
            return await _genreRepository.AddAsync(genre);
        }
        public async Task<Genre> UpdateGenreAsync(Genre genre)
        {
            await _genreRepository.UpdateAsync(genre);
            return genre;
        }
        public async Task<bool> DeleteGenreAsync(int id)
        {
            return await _genreRepository.DeleteByIdAsync(id);
        }
    }
}
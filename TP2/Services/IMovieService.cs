using TP2.Models;
namespace TP2.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(int id);
        Task<Movie> CreateMovieAsync(Movie movie);
        Task<Movie> UpdateMovieAsync(Movie movie);
        Task<bool> DeleteMovieAsync(int id);
        Task<IEnumerable<Genre>> GetAllGenresAsync();
        Task<IEnumerable<Movie>> GetActionMoviesWithStockAsync();
        Task<IEnumerable<Movie>> GetMoviesOrderedByDateAndNameAsync();
        Task<int> GetTotalMoviesCountAsync();
        Task<IEnumerable<Customer>> GetSubscribedCustomersWithHighDiscountAsync();
        Task<IEnumerable<object>> GetMoviesWithGenresAsync();
        Task<IEnumerable<Genre>> GetTop3PopularGenresAsync();
        Task<IEnumerable<Movie>> GetFilteredMoviesAsync(string? name, int? genreId, int? minStock, int? maxStock);
    }
}

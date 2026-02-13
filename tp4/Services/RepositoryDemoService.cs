using AssetStore.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace AssetStore.Services
{
    public interface IRepositoryDemoService
    {
        Task<int> GetTotalItemsAsync();
        Task<int> GetTotalMembersAsync();
        Task<int> GetTotalGenresAsync();
        Task<List<string>> GetGenreNamesAsync();
        Task<List<string>> GetMemberNamesAsync();
    }
    public class RepositoryDemoService : IRepositoryDemoService
    {
        private readonly IUnitOfWork _unitOfWork;
        public RepositoryDemoService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<int> GetTotalItemsAsync()
        {
            return await _unitOfWork.Items.CountAsync();
        }
        public async Task<int> GetTotalMembersAsync()
        {
            return await _unitOfWork.Members.CountAsync();
        }
        public async Task<int> GetTotalGenresAsync()
        {
            return await _unitOfWork.Genres.CountAsync();
        }
        public async Task<List<string>> GetGenreNamesAsync()
        {
            var genres = await _unitOfWork.Genres.GetAllAsync();
            var names = new List<string>();
            foreach (var genre in genres)
            {
                names.Add(genre.Name);
            }
            return names;
        }
        public async Task<List<string>> GetMemberNamesAsync()
        {
            var customers = await _unitOfWork.Members.GetAllAsync();
            var names = new List<string>();
            foreach (var customer in customers)
            {
                names.Add($"{customer.FirstName} {customer.LastName}");
            }
            return names;
        }
    }
}

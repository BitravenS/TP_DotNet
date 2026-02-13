using AssetStore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace AssetStore.Repositories
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<List<Member>> GetAllMembersWithMembershipAsync();
        Task<List<Member>> GetMembersByMembershipAsync(int membershipTypeId);
        Task<List<Member>> GetNewsletterSubscribersAsync();
        Task<List<Member>> GetMembersWithHighDiscountAsync();
        Task<List<Member>> SearchMembersAsync(string searchTerm);
    }
}

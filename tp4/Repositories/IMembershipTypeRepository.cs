using AssetStore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace AssetStore.Repositories
{
    public interface IMembershipTypeRepository : IGenericRepository<MembershipType>
    {
        Task<List<MembershipType>> GetAllMembershipTypesWithMembersAsync();
        Task<List<MembershipType>> GetMembershipTypesWithDiscountAsync(decimal discountPercentage);
    }
}

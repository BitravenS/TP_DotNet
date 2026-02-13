using Microsoft.EntityFrameworkCore;
using AssetStore.Data;
using AssetStore.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace AssetStore.Repositories
{
    public class MembershipTypeRepository : GenericRepository<MembershipType>, IMembershipTypeRepository
    {
        private readonly ApplicationDbContext _context;
        public MembershipTypeRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<MembershipType>> GetAllMembershipTypesWithMembersAsync()
        {
            return await _context.MembershipTypes
                .Include(m => m.Members)
                .ToListAsync();
        }
        public async Task<List<MembershipType>> GetMembershipTypesWithDiscountAsync(decimal discountPercentage)
        {
            return await _context.MembershipTypes
                .Include(m => m.Members)
                .Where(m => m.DiscountRate > discountPercentage)
                .ToListAsync();
        }
    }
}

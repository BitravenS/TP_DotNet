using Microsoft.EntityFrameworkCore;
using AssetStore.Data;
using AssetStore.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace AssetStore.Repositories
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly ApplicationDbContext _context;
        public MemberRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<Member>> GetAllMembersWithMembershipAsync()
        {
            return await _context.Members
                .Include(c => c.MembershipType)
                .ToListAsync();
        }
        public async Task<List<Member>> GetMembersByMembershipAsync(int membershipTypeId)
        {
            return await _context.Members
                .Include(c => c.MembershipType)
                .Where(c => c.MembershipTypeId == membershipTypeId)
                .ToListAsync();
        }
        public async Task<List<Member>> GetNewsletterSubscribersAsync()
        {
            return await _context.Members
                .Include(c => c.MembershipType)
                .Where(c => c.IsSubscribedToNewsletter)
                .ToListAsync();
        }
        public async Task<List<Member>> GetMembersWithHighDiscountAsync()
        {
            return await _context.Members
                .Include(c => c.MembershipType)
                .Where(c => c.MembershipType.DiscountRate > 10)
                .ToListAsync();
        }
        public async Task<List<Member>> SearchMembersAsync(string searchTerm)
        {
            return await _context.Members
                .Include(c => c.MembershipType)
                .Where(c => c.FirstName.Contains(searchTerm) || 
                           c.LastName.Contains(searchTerm) || 
                           c.Email.Contains(searchTerm))
                .ToListAsync();
        }
    }
}

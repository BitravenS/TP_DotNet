using TP2.Models;
using TP2.Repositories;
namespace TP2.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IGenericRepository<MembershipType> _membershipRepository;
        public CustomerService(ICustomerRepository customerRepository, IGenericRepository<MembershipType> membershipRepository)
        {
            _customerRepository = customerRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _customerRepository.GetAllAsync();
        }
        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _customerRepository.GetByIdWithMembershipTypeAsync(id);
        }
        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            return await _customerRepository.AddAsync(customer);
        }
        public async Task<Customer> UpdateCustomerAsync(Customer customer)
        {
            await _customerRepository.UpdateAsync(customer);
            return customer;
        }
        public async Task<bool> DeleteCustomerAsync(int id)
        {
            return await _customerRepository.DeleteByIdAsync(id);
        }
        public async Task<IEnumerable<Customer>> GetCustomersWithMembershipAsync()
        {
            return await _customerRepository.GetAllWithMembershipTypeAsync();
        }
        public async Task<IEnumerable<MembershipType>> GetAllMembershipTypesAsync()
        {
            return await _membershipRepository.GetAllAsync();
        }
    }
}
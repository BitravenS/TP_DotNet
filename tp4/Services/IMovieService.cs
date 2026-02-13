using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace AssetStore.Services
{
    public interface IItemService
    {
        Task<List<ItemServiceDTO>> GetActionItemsWithStockAsync();
        Task<List<ItemServiceDTO>> GetItemsSortedByReleaseDateAndTitleAsync();
        Task<int> GetTotalItemCountAsync();
        Task<List<MemberServiceDTO>> GetSubscribedMembersWithHighDiscountAsync();
        Task<List<ItemGenreDTO>> GetItemsWithGenresAsync();
        Task<List<GenreCountDTO>> GetTop3GenresWithMostItemsAsync();
    }
    public class ItemServiceDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int Duration { get; set; }
        public decimal Rating { get; set; }
        public int GenreId { get; set; }
        public string? GenreName { get; set; }
        public string? ImageFile { get; set; }
        public int Stock { get; set; }
    }
    public class MemberServiceDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int MembershipTypeId { get; set; }
        public string? MembershipTypeName { get; set; }
        public decimal DiscountRate { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsSubscribedToNewsletter { get; set; }
    }
    public class ItemGenreDTO
    {
        public int ItemId { get; set; }
        public string ItemTitle { get; set; } = string.Empty;
        public string? GenreName { get; set; }
        public string? Display { get; set; } 
    }
    public class GenreCountDTO
    {
        public int GenreId { get; set; }
        public string? GenreName { get; set; }
        public int ItemCount { get; set; }
    }
}

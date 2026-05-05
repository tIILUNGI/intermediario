using Intermediate.API.DTOs;
using Intermediate.API.Models.Entities;

namespace Intermediate.API.Services.Interfaces;

public interface IListingService
{
    Task<IEnumerable<ListingReadDto>> GetAllListingsAsync(string? type, decimal? minPrice, decimal? maxPrice, string? location);
    Task<ListingReadDto?> GetListingByIdAsync(int id);
    Task<ListingReadDto> CreateListingAsync(ListingCreateDto listingDto, int userId);
    Task<bool> UpdateListingAsync(int id, ListingUpdateDto listingDto, int userId);
    Task<bool> DeleteListingAsync(int id, int userId);
}

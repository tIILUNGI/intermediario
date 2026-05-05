using Intermediate.API.DTOs;
using Intermediate.API.Models.Entities;
using Intermediate.API.Repositories.Interfaces;
using Intermediate.API.Services.Interfaces;

namespace Intermediate.API.Services;

public class ListingService : IListingService
{
    private readonly IListingRepository _listingRepository;

    public ListingService(IListingRepository listingRepository)
    {
        _listingRepository = listingRepository;
    }

    public async Task<IEnumerable<ListingReadDto>> GetAllListingsAsync(string? type, decimal? minPrice, decimal? maxPrice, string? location)
    {
        var listings = await _listingRepository.GetWithImagesAsync();

        var query = listings.AsQueryable();

        if (!string.IsNullOrEmpty(type))
            query = query.Where(l => l.Type.ToString().Equals(type, StringComparison.OrdinalIgnoreCase));

        if (minPrice.HasValue)
            query = query.Where(l => l.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(l => l.Price <= maxPrice.Value);

        if (!string.IsNullOrEmpty(location))
            query = query.Where(l => l.Address.Contains(location, StringComparison.OrdinalIgnoreCase));

        return query.Select(l => MapToReadDto(l)).ToList();
    }

    public async Task<ListingReadDto?> GetListingByIdAsync(int id)
    {
        var listing = await _listingRepository.GetWithImagesByIdAsync(id);
        return listing == null ? null : MapToReadDto(listing);
    }

    public async Task<ListingReadDto> CreateListingAsync(ListingCreateDto listingDto, int userId)
    {
        var listing = new Listing
        {
            Title = listingDto.Title,
            Description = listingDto.Description,
            Price = listingDto.Price,
            Type = listingDto.Type,
            Address = listingDto.Address,
            Latitude = listingDto.Latitude,
            Longitude = listingDto.Longitude,
            UserId = userId
        };

        await _listingRepository.AddAsync(listing);
        await _listingRepository.SaveChangesAsync();

        return MapToReadDto(listing);
    }

    public async Task<bool> UpdateListingAsync(int id, ListingUpdateDto listingDto, int userId)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null || listing.UserId != userId) return false;

        listing.Title = listingDto.Title;
        listing.Description = listingDto.Description;
        listing.Price = listingDto.Price;
        listing.Address = listingDto.Address;

        _listingRepository.Update(listing);
        return await _listingRepository.SaveChangesAsync();
    }

    public async Task<bool> DeleteListingAsync(int id, int userId)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null || listing.UserId != userId) return false;

        _listingRepository.Remove(listing);
        return await _listingRepository.SaveChangesAsync();
    }

    private static ListingReadDto MapToReadDto(Listing l)
    {
        return new ListingReadDto
        {
            Id = l.Id,
            Title = l.Title,
            Description = l.Description,
            Price = l.Price,
            Type = l.Type.ToString(),
            Address = l.Address,
            Latitude = l.Latitude,
            Longitude = l.Longitude,
            Status = l.Status.ToString(),
            CreatedAt = l.CreatedAt,
            UserId = l.UserId,
            SellerName = l.User?.Name ?? "Unknown",
            Images = l.Images.Select(i => new ImageDto { Id = i.Id, Url = i.Url }).ToList()
        };
    }
}

using Intermediate.API.DTOs;
using Intermediate.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Intermediate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ListingsController : ControllerBase
{
    private readonly IListingService _listingService;

    public ListingsController(IListingService listingService)
    {
        _listingService = listingService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ListingReadDto>>> GetListings(
        [FromQuery] string? type,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? location)
    {
        var listings = await _listingService.GetAllListingsAsync(type, minPrice, maxPrice, location);
        return Ok(listings);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ListingReadDto>> GetListing(int id)
    {
        var listing = await _listingService.GetListingByIdAsync(id);
        if (listing == null) return NotFound();
        return Ok(listing);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ListingReadDto>> CreateListing(ListingCreateDto listingDto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var listing = await _listingService.CreateListingAsync(listingDto, userId);
        return CreatedAtAction(nameof(GetListing), new { id = listing.Id }, listing);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateListing(int id, ListingUpdateDto listingDto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _listingService.UpdateListingAsync(id, listingDto, userId);
        if (!result) return BadRequest("Could not update listing or unauthorized");
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteListing(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _listingService.DeleteListingAsync(id, userId);
        if (!result) return BadRequest("Could not delete listing or unauthorized");
        return NoContent();
    }
}

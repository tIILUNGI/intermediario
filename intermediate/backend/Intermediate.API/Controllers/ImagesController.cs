using Intermediate.API.Data;
using Intermediate.API.DTOs;
using Intermediate.API.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Intermediate.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ImagesController : ControllerBase
{
    private readonly DataContext _context;

    public ImagesController(DataContext context)
    {
        _context = context;
    }

    [HttpPost("{listingId}")]
    public async Task<ActionResult<ImageDto>> AddImage(int listingId, IFormFile file)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var listing = await _context.Listings.FirstOrDefaultAsync(l => l.Id == listingId && l.UserId == userId);

        if (listing == null) return NotFound();

        // Simulated Cloudinary Upload
        var image = new Image
        {
            Url = "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=800&q=80",
            PublicId = Guid.NewGuid().ToString(),
            ListingId = listingId
        };

        listing.Images.Add(image);

        if (await _context.SaveChangesAsync() > 0)
        {
            return Ok(new ImageDto { Id = image.Id, Url = image.Url });
        }

        return BadRequest("Failed to add image");
    }

    [HttpDelete("{imageId}")]
    public async Task<IActionResult> DeleteImage(int imageId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var image = await _context.Images
            .Include(i => i.Listing)
            .FirstOrDefaultAsync(i => i.Id == imageId && i.Listing.UserId == userId);

        if (image == null) return NotFound();

        _context.Images.Remove(image);

        if (await _context.SaveChangesAsync() > 0) return Ok();

        return BadRequest("Failed to delete image");
    }
}

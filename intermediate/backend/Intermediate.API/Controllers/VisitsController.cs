using Intermediate.API.Data;
using Intermediate.API.DTOs;
using Intermediate.API.Models.Entities;
using Intermediate.API.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Intermediate.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class VisitsController : ControllerBase
{
    private readonly DataContext _context;

    public VisitsController(DataContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VisitDto>>> GetVisits()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);

        var visits = await _context.Visits
            .Include(v => v.Visitor)
            .Include(v => v.Listing)
            .Where(v => v.VisitorId == userId || v.Listing.UserId == userId)
            .ToListAsync();

        return Ok(visits.Select(v => new VisitDto
        {
            Id = v.Id,
            ScheduledAt = v.ScheduledAt,
            Status = v.Status.ToString(),
            Notes = v.Notes,
            VisitorId = v.VisitorId,
            VisitorName = v.Visitor.Name,
            ListingId = v.ListingId,
            ListingTitle = v.Listing.Title
        }));
    }

    [HttpPost]
    public async Task<ActionResult<VisitDto>> RequestVisit(VisitCreateDto visitDto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);

        var visit = new Visit
        {
            ScheduledAt = visitDto.ScheduledAt,
            Notes = visitDto.Notes,
            VisitorId = userId,
            ListingId = visitDto.ListingId
        };

        _context.Visits.Add(visit);

        if (await _context.SaveChangesAsync() > 0)
        {
            return Ok(); // Simplified
        }

        return BadRequest("Failed to request visit");
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateVisitStatus(int id, [FromBody] VisitStatus status)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var visit = await _context.Visits.Include(v => v.Listing).FirstOrDefaultAsync(v => v.Id == id);

        if (visit == null) return NotFound();

        // Only owner of listing can accept/reject, or visitor can cancel
        if (visit.Listing.UserId != userId && visit.VisitorId != userId) return Unauthorized();

        visit.Status = status;

        if (await _context.SaveChangesAsync() > 0) return NoContent();

        return BadRequest("Failed to update status");
    }
}

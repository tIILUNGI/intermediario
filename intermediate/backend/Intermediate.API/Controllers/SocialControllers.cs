using Intermediate.API.Data;
using Intermediate.API.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Intermediate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly DataContext _context;

    public ReviewsController(DataContext context)
    {
        _context = context;
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<Review>>> GetUserReviews(int userId)
    {
        var reviews = await _context.Reviews
            .Include(r => r.Reviewer)
            .Where(r => r.ReviewedId == userId)
            .ToListAsync();
        return Ok(reviews);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddReview(Review review)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        review.ReviewerId = userId;
        review.CreatedAt = DateTime.UtcNow;

        _context.Reviews.Add(review);
        if (await _context.SaveChangesAsync() > 0) return Ok();
        return BadRequest("Failed to add review");
    }
}

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly DataContext _context;

    public ReportsController(DataContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> SubmitReport(Report report)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        report.ReporterId = userId;
        report.CreatedAt = DateTime.UtcNow;

        _context.Reports.Add(report);
        if (await _context.SaveChangesAsync() > 0) return Ok();
        return BadRequest("Failed to submit report");
    }
}

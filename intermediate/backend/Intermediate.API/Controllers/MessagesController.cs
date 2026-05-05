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
public class MessagesController : ControllerBase
{
    private readonly DataContext _context;

    public MessagesController(DataContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MessageDto>>> GetMessages()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);

        var messages = await _context.Messages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Where(m => m.SenderId == userId || m.ReceiverId == userId)
            .OrderByDescending(m => m.SentAt)
            .ToListAsync();

        return Ok(messages.Select(m => new MessageDto
        {
            Id = m.Id,
            Content = m.Content,
            SentAt = m.SentAt,
            IsRead = m.IsRead,
            SenderId = m.SenderId,
            SenderName = m.Sender.Name,
            ReceiverId = m.ReceiverId,
            ReceiverName = m.Receiver.Name,
            ListingId = m.ListingId
        }));
    }

    [HttpPost]
    public async Task<ActionResult<MessageDto>> SendMessage(MessageCreateDto messageDto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);

        var message = new Message
        {
            Content = messageDto.Content,
            SenderId = userId,
            ReceiverId = messageDto.ReceiverId,
            ListingId = messageDto.ListingId
        };

        _context.Messages.Add(message);

        if (await _context.SaveChangesAsync() > 0)
        {
            var sender = await _context.Users.FindAsync(userId);
            var receiver = await _context.Users.FindAsync(messageDto.ReceiverId);

            return Ok(new MessageDto
            {
                Id = message.Id,
                Content = message.Content,
                SentAt = message.SentAt,
                IsRead = message.IsRead,
                SenderId = message.SenderId,
                SenderName = sender?.Name ?? "Unknown",
                ReceiverId = message.ReceiverId,
                ReceiverName = receiver?.Name ?? "Unknown",
                ListingId = message.ListingId
            });
        }

        return BadRequest("Failed to send message");
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Controllers.Api;

/// <summary>Reads and sends private messages between active gig participants.</summary>
[ApiController]
[Route("api/gigs/{gigId:int}/messages")]
[Authorize]
public class MessagesApiController(SideGigContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(int gigId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var gig = await db.Gigs.FindAsync(gigId);

        if (gig is null) return NotFound();

        // Only participants in an "InProgress" gig can read messages
        bool isParticipant = gig.Status == GigStatus.InProgress && 
                             (gig.PosterId == userId || gig.AcceptedStudentId == userId);

        if (!isParticipant) return Forbid();

        var messages = await db.Messages
            .Where(m => m.GigId == gigId)
            .OrderBy(m => m.SentAt)
            .Select(m => new 
            { 
                m.Id, 
                m.Body, 
                m.SenderId, 
                m.SentAt 
            })
            .ToListAsync();

        return Ok(messages);
    }

    [HttpPost]
    public async Task<IActionResult> Send(int gigId, [FromBody] MessageInput input)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var gig = await db.Gigs.FindAsync(gigId);

        if (gig is null) return NotFound();

        // Security check: Is the user actually part of this active gig?
        bool isParticipant = gig.Status == GigStatus.InProgress && 
                             (gig.PosterId == userId || gig.AcceptedStudentId == userId);

        if (!isParticipant) return Forbid();

        // Determine who the recipient is (The other person in the chat)
        var recipientId = userId == gig.PosterId ? gig.AcceptedStudentId : gig.PosterId;
        
        if (recipientId == null) return Conflict("No recipient found for this gig.");

        var message = new Message 
        { 
            GigId = gigId, 
            SenderId = userId, 
            RecipientId = recipientId, 
            Body = input.Body.Trim() 
        };

        db.Messages.Add(message);
        await db.SaveChangesAsync();

        return Created($"/api/gigs/{gigId}/messages/{message.Id}", new 
        { 
            message.Id, 
            message.Body, 
            message.SenderId, 
            message.SentAt 
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int gigId, int id, [FromBody] MessageInput input)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var message = await db.Messages
            .FirstOrDefaultAsync(m => m.Id == id && m.GigId == gigId);

        if (message is null) return NotFound();

        // Only the person who wrote the message can edit it
        if (message.SenderId != User.FindFirstValue(ClaimTypes.NameIdentifier)) 
            return Forbid();

        message.Body = input.Body.Trim();
        await db.SaveChangesAsync();
        
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int gigId, int id)
    {
        var message = await db.Messages
            .FirstOrDefaultAsync(m => m.Id == id && m.GigId == gigId);

        if (message is null) return NotFound();

        // Only the sender can delete their own message
        if (message.SenderId != User.FindFirstValue(ClaimTypes.NameIdentifier)) 
            return Forbid();

        db.Messages.Remove(message);
        await db.SaveChangesAsync();
        
        return NoContent();
    }
}

public class MessageInput
{
    [Required]
    [StringLength(1000)]
    public string Body { get; set; } = "";
}

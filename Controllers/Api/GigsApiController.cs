using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;

namespace SideGig1stRev.Controllers.Api;

/// <summary>JSON endpoints for gig search and gig CRUD.</summary>
[ApiController]
[Route("api/gigs")]
public class GigsApiController(SideGigContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var query = db.Gigs.Where(g => g.Status == GigStatus.Open);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(g => g.Title.Contains(search) || g.Description.Contains(search));
        }

        var results = await query
            .OrderByDescending(g => g.PostedAt)
            .Take(30)
            .Select(g => new 
            { 
                g.Id, 
                g.Title, 
                g.Category, 
                g.Description, 
                g.Pay, 
                g.Location, 
                g.Deadline, 
                Status = g.Status.ToString() 
            })
            .ToListAsync();

        return Ok(results);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var gig = await db.Gigs
            .Select(g => new 
            { 
                g.Id, 
                g.Title, 
                g.Category, 
                g.Description, 
                g.Pay, 
                g.Location, 
                g.Deadline, 
                Status = g.Status.ToString() 
            })
            .FirstOrDefaultAsync(g => g.Id == id);

        return gig is null ? NotFound() : Ok(gig);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(GigFormViewModel input)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var gig = new Gig 
        { 
            Title = input.Title, 
            Description = input.Description, 
            Category = input.Category,
            Pay = input.Pay, 
            Location = input.Location, 
            Deadline = input.Deadline,
            PosterId = User.FindFirstValue(ClaimTypes.NameIdentifier)! 
        };

        db.Gigs.Add(gig);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = gig.Id }, new { gig.Id, gig.Title });
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, GigFormViewModel input)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var gig = await db.Gigs.FindAsync(id);
        if (gig is null) return NotFound();
        
        if (gig.PosterId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();
        if (gig.Status != GigStatus.Open) return Conflict("Only open gigs can be edited.");

        gig.Title = input.Title;
        gig.Description = input.Description;
        gig.Category = input.Category;
        gig.Pay = input.Pay;
        gig.Location = input.Location;
        gig.Deadline = input.Deadline;

        await db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var gig = await db.Gigs.FindAsync(id);
        if (gig is null) return NotFound();

        if (gig.PosterId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();
        
        // Check if anyone has already bid on this gig
        bool hasActivity = await db.Bids.AnyAsync(b => b.GigId == id);
        if (gig.Status != GigStatus.Open || hasActivity) 
            return Conflict("This gig has activity and cannot be deleted.");

        db.Gigs.Remove(gig);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

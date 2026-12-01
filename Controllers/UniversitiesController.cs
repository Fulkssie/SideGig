using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;

namespace SideGig1stRev.Controllers;

/// <summary>Lets moderators manage campus names and student email domains.</summary>
[Authorize(Roles = "Moderator")]
public class UniversitiesController(SideGigContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Include Students so the moderator can see how many are assigned to a campus
        var universities = await db.Universities
            .Include(u => u.Students)
            .OrderBy(u => u.Name)
            .ToListAsync();

        return View(universities);
    }

    [HttpGet]
    public IActionResult Create() => View(new University());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(University model)
    {
        // Clean the domain: " @School.edu " -> "school.edu"
        model.EmailDomain = model.EmailDomain.Trim().TrimStart('@').ToLowerInvariant();

        if (!ModelState.IsValid)
            return View(model);

        db.Universities.Add(model);
        await db.SaveChangesAsync();

        TempData["Notice"] = "University added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var campus = await db.Universities.FindAsync(id);
        if (campus is null) return NotFound();

        return View(campus);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, University model)
    {
        if (id != model.Id) return BadRequest();

        // 1. Find the existing record from the database
        var existingCampus = await db.Universities.FindAsync(id);
        if (existingCampus is null) return NotFound();

        // 2. Clean the incoming data
        model.EmailDomain = model.EmailDomain.Trim().TrimStart('@').ToLowerInvariant();

        if (!ModelState.IsValid)
            return View(model);

        // 3. Update ONLY the fields allowed to be edited
        // This prevents overwriting metadata like CreatedAt or Relationship IDs
        existingCampus.Name = model.Name;
        existingCampus.EmailDomain = model.EmailDomain;

        // 4. Save changes to the tracked entity
        await db.SaveChangesAsync();

        TempData["Notice"] = "University updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var campus = await db.Universities.FindAsync(id);
        if (campus is null) return NotFound();

        // Correctly checking the Users table (ApplicationUser) for the UniversityId
        bool hasStudents = await db.Users.AnyAsync(u => u.UniversityId == id);

        if (hasStudents)
        {
            TempData["Error"] = "Cannot delete a university that still has students assigned to it.";
            return RedirectToAction(nameof(Index));
        }

        db.Universities.Remove(campus);
        await db.SaveChangesAsync();

        TempData["Notice"] = "University removed.";
        return RedirectToAction(nameof(Index));
    }

}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;

namespace SideGig1stRev.Controllers;

/// <summary>Lets students view and update their own profile.</summary>
[Authorize]
public class ProfileController(UserManager<ApplicationUser> users, SideGigContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();

        // Calculate rating statistics
        var ratings = await db.Reviews
            .Where(r => r.SubjectId == user.Id)
            .Select(r => r.Rating)
            .ToListAsync();

        var model = new ProfileViewModel
        {
            DisplayName = user.DisplayName ?? "",
            Email = user.Email,
            UniversityId = user.UniversityId,
            ReviewCount = ratings.Count,
            AverageRating = ratings.Any() ? ratings.Average() : 0
        };

        await LoadUniversities(model.UniversityId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(ProfileViewModel model)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();

        // validate University and email domain
        if (model.UniversityId.HasValue)
        {
            var school = await db.Universities.FindAsync(model.UniversityId.Value);

            if (school == null)
            {
                ModelState.AddModelError(nameof(model.UniversityId), "Choose a valid campus.");
            }
            //nullable state is okay!!
            else if (!user.Email.EndsWith("@" + school.EmailDomain, StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(nameof(model.UniversityId), $"Your email does not match @{school.EmailDomain}.");
            }
        }

        if (!ModelState.IsValid)
        {
            await LoadUniversities(model.UniversityId);
            return View("Index", model);
        }

        // apply changes
        user.DisplayName = model.DisplayName.Trim();
        user.UniversityId = model.UniversityId;

        var result = await users.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            await LoadUniversities(model.UniversityId);
            return View("Index", model);
        }

        TempData["Notice"] = "Your profile was updated.";
        return RedirectToAction(nameof(Index));
    }
    /// <summary>
    /// Loads the list of universities for the dropdown in the profile form.
    /// </summary>
    private async Task LoadUniversities(int? selectedId)
    {
        var universities = await db.Universities
            .OrderBy(x => x.Name)
            .ToListAsync();

        ViewBag.Universities = new SelectList(universities, "Id", "Name", selectedId);
    }
}

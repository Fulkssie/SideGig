using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;

namespace SideGig1stRev.Controllers;

/// <summary>Registers, signs in, and signs out student accounts.</summary>
public class AccountController(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    SideGigContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Register()
    {
        await LoadUniversities();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        var school = model.UniversityId.HasValue 
            ? await db.Universities.FindAsync(model.UniversityId.Value) 
            : null;

        // 1. Validation Logic
        if (model.UniversityId.HasValue && school == null)
            ModelState.AddModelError(nameof(model.UniversityId), "Choose a valid campus.");

        if (school != null && !model.Email.EndsWith("@" + school.EmailDomain, StringComparison.OrdinalIgnoreCase))
            ModelState.AddModelError(nameof(model.Email), $"Use your @{school.EmailDomain} student email.");

        if (!ModelState.IsValid)
        {
            await LoadUniversities();
            return View(model);
        }

        // 2. Create User
        var user = new ApplicationUser 
        { 
            UserName = model.Email, 
            Email = model.Email, 
            DisplayName = model.DisplayName, 
            UniversityId = model.UniversityId 
        };

        var result = await users.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            await signIn.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }

        // 3. Handle Errors
        foreach (var error in result.Errors) 
            ModelState.AddModelError(string.Empty, error.Description);

        await LoadUniversities();
        return View(model);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null) 
        => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await signIn.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded) 
            return LocalRedirect(model.ReturnUrl ?? Url.Action("Index", "Home")!);

        ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    private async Task LoadUniversities() 
    {
        ViewBag.Universities = new SelectList(
            await db.Universities.OrderBy(x => x.Name).ToListAsync(), 
            nameof(University.Id), 
            nameof(University.Name)
        );
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using Microsoft.EntityFrameworkCore.Design;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("SideGig")
    ?? throw new InvalidOperationException("Set ConnectionStrings:SideGig in local user secrets. See README.md.");

builder.Services.AddDbContext<SideGigContext>(options => options.UseMySQL(connection));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<SideGigContext>()
    .AddDefaultTokenProviders();
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");
builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SideGigContext>();
    await db.Database.EnsureCreatedAsync();
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    if (!await roles.RoleExistsAsync("Moderator")) await roles.CreateAsync(new IdentityRole("Moderator"));
    var moderatorEmail = builder.Configuration["Moderation:Email"];
    if (!string.IsNullOrWhiteSpace(moderatorEmail))
    {
        var moderator = await scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().FindByEmailAsync(moderatorEmail);
        if (moderator is not null && !await scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().IsInRoleAsync(moderator, "Moderator"))
            await scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().AddToRoleAsync(moderator, "Moderator");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllers();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.Run();

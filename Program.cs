using BowlingLeague.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Connection string lives in appsettings.json (ConnectionStrings:BowlingLeagueDbConnection)
builder.Services.AddDbContext<BowlingLeagueContext>(options =>
    options.UseSqlite(builder.Configuration["ConnectionStrings:BowlingLeagueDbConnection"]));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Routes carry team id/name and page number for the roster pages
app.MapControllerRoute("TeamNamePageNum",
    "TeamName/{teamID}/{teamName}/{pageNum}",
    new { Controller = "Home", action = "Index" });

app.MapControllerRoute("TeamID",
    "Team/{teamID}/{teamName}",
    new { Controller = "Home", action = "Index" });

app.MapControllerRoute("PageNum",
    "{pageNum}",
    new { Controller = "Home", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

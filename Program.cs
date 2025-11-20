using Microsoft.EntityFrameworkCore;
using CampusRoomFinder.Models;
using System.Diagnostics; // Added for launching browser

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=campus.db"));

var app = builder.Build();

// create DB if not exists - empty DB per request
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Exception handling middleware (must be first)
if (app.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();
else
    app.UseExceptionHandler("/Home/Error");

// Static files middleware
app.UseStaticFiles();

// Routing middleware
app.UseRouting();

// Endpoints (all Map* calls must be after UseRouting)
app.MapGet("/health", () => Results.Text("ok"));
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

// Add the URL and automatically open browser
var url = "http://localhost:5000";
app.Urls.Add(url);

try
{
    Process.Start(new ProcessStartInfo
    {
        FileName = url,
        UseShellExecute = true
    });
    Console.WriteLine($"Browser opened automatically at {url}");
}
catch (Exception ex)
{
    Console.WriteLine("Could not open browser automatically: " + ex.Message);
}

app.Run();

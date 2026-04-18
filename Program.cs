using Microsoft.EntityFrameworkCore;
using SportsStore.Models.Data;
using SportsStore.Services;
using SportsStore.Data; // <--- FIXED: Added this to find the DbInitializer class

var builder = WebApplication.CreateBuilder(args);

// 1. Add Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Add Session Support (Crucial for Cart)
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews();

// 3. Register our Cart Service
builder.Services.AddScoped<ICartService, CartService>();

var app = builder.Build();

// Database Seeding Logic
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
    DbInitializer.Initialize(db);  // This now works because of the 'using SportsStore.Data' above
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// MUST be between UseRouting and UseAuthorization
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

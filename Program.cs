using BookStore.Data;
using BookStore.Models;
using BookStore.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient<OpenLibraryService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<RecommendationService>();
builder.Services.AddHttpClient<AzureMLService>();
builder.Services.AddScoped<SimpleMLService>();

// Admin Services
builder.Services.AddScoped<AdminAnalyticsService>();
builder.Services.AddScoped<UserManagementService>();
builder.Services.AddScoped<ContentManagementService>();
builder.Services.AddScoped<SystemAdminService>();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 3;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Add memory cache for performance
builder.Services.AddMemoryCache();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
    
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    
    string[] roles = { "Admin", "Manager", "Customer" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
    
    if (await userManager.FindByEmailAsync("admin@bookstore.com") == null)
    {
        var admin = new ApplicationUser { UserName = "admin@bookstore.com", Email = "admin@bookstore.com", FullName = "Admin User" };
        await userManager.CreateAsync(admin, "admin123");
        await userManager.AddToRoleAsync(admin, "Admin");
    }
    
    // Seed sample categories if none exist
    if (!await context.Categories.AnyAsync())
    {
        var categories = new[]
        {
            new Category { Name = "Fiction", Description = "Fictional stories and novels" },
            new Category { Name = "Non-Fiction", Description = "Educational and factual books" },
            new Category { Name = "Science Fiction", Description = "Futuristic and scientific stories" },
            new Category { Name = "Mystery", Description = "Mystery and thriller books" },
            new Category { Name = "Romance", Description = "Romantic stories" },
            new Category { Name = "Biography", Description = "Life stories of notable people" }
        };
        
        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();
    }
    
    // Seed sample coupons
    if (!await context.Coupons.AnyAsync())
    {
        var coupons = new[]
        {
            new Coupon { Code = "WELCOME10", DiscountPercentage = 10, ExpiryDate = DateTime.Now.AddMonths(6), UsageLimit = 1000 },
            new Coupon { Code = "SAVE5", DiscountAmount = 5, ExpiryDate = DateTime.Now.AddMonths(3), UsageLimit = 500 },
            new Coupon { Code = "BOOKWORM", DiscountPercentage = 15, ExpiryDate = DateTime.Now.AddMonths(12), UsageLimit = 100 }
        };
        
        context.Coupons.AddRange(coupons);
        await context.SaveChangesAsync();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();

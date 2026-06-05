using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using WebsiteBanHang.Models;
using WebsiteBanHang.Repositories;
using WebsiteBanHang.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = $"/Identity/Account/Login";
    options.LogoutPath = $"/Identity/Account/Logout";
    options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
});

builder.Services.AddRazorPages();
builder.Services.AddTransient<IEmailSender, EmailSender>();

// Register Session Services & HttpContextAccessor
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

var app = builder.Build();

// Seed Categories and Products if empty
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();
        if (!context.Categories.Any())
        {
            var phone = new Category { Name = "Điện thoại" };
            var laptop = new Category { Name = "Laptop" };
            var headphone = new Category { Name = "Tai nghe" };
            var tablet = new Category { Name = "Máy tính bảng" };
            var keyboard = new Category { Name = "Bàn phím cơ" };

            context.Categories.AddRange(phone, laptop, headphone, tablet, keyboard);
            context.SaveChanges();

            if (!context.Products.Any())
            {
                context.Products.AddRange(
                    new Product { Name = "iPhone 15 Pro Max", Price = 34990000, Description = "Thiết kế titan bền bỉ, chip A17 Pro mạnh mẽ, hệ thống camera nâng cấp vượt trội.", ImageUrl = "/images/default-placeholder.png", CategoryId = phone.Id },
                    new Product { Name = "MacBook Air M3 2024", Price = 27990000, Description = "Mỏng nhẹ đỉnh cao, hiệu năng vượt giới hạn với chip Apple M3 thế hệ mới nhất.", ImageUrl = "/images/default-placeholder.png", CategoryId = laptop.Id },
                    new Product { Name = "Sony WH-1000XM5", Price = 6490000, Description = "Tai nghe chống ồn đỉnh cao, thời lượng pin ấn tượng, âm thanh độ phân giải cao.", ImageUrl = "/images/default-placeholder.png", CategoryId = headphone.Id }
                );
                context.SaveChanges();
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi xảy ra khi tự động seeding dữ liệu mẫu.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();

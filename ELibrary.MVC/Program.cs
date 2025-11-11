using ELibrary.MVC.Common.Services;
using ELibrary.MVC.Data;
using ELibrary.MVC.Data.Entities;
using ELibrary.MVC.Data.Entities.Identities;
using ELibrary.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddRazorPages();

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ELibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ELibraryConnection")));

builder.Services.AddDbContext<ELibraryIdentityDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ELibraryIdentityConnection")));

builder.Services.AddIdentity<ELibraryUser, ELibraryRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    // Password settings 
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    // Lockout settings 
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    options.Lockout.AllowedForNewUsers = true;
    // User settings 
    options.User.RequireUniqueEmail = true;
    // Sign-in settings 
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedPhoneNumber = false;
})
    .AddEntityFrameworkStores<ELibraryIdentityDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    //options.LoginPath = "/Identity/Account/Login";
    options.LoginPath = "/Authentication/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<IUrlShortenerService, UrlShortenerService>();
builder.Services.AddScoped<QrCodeService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Media}/{action=Upload}/{id?}");
//pattern: "{controller=Authors}/{action=Create}/{id?}");

app.MapControllerRoute(
    name: "shortUrl",
    pattern: "{code}",
    defaults: new { controller = "Urls", action = "Redirect" },
    constraints: new { code = @"^[a-zA-Z0-9_-]{3,20}$" }
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Urls}/{action=create}/{id?}");

app.MapRazorPages();

app.Run();

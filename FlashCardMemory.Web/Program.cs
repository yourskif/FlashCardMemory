using System;
using System.IO;
using FlashCardMemory.Persistence.Data;
using FlashCardMemory.Web.Configuration;
using FlashCardMemory.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =====================
// ПІДКЛЮЧЕННЯ ДО ІСНУЮЧОЇ БАЗИ WinForms
// =====================

var contentRoot = builder.Environment.ContentRootPath;

var dbPath = Path.GetFullPath(
    Path.Combine(
        contentRoot,
        "..",
        "FlashCardMemory.WinForms",
        "bin",
        "Debug",
        "net8.0-windows",
        "flashcards.db"));

var connectionString = $"Data Source={dbPath}";

builder.Services.AddDbContext<FlashcardsDbContext>(options =>
    options.UseSqlite(connectionString));

// =====================
// НАЛАШТУВАННЯ (AppSettings) – глобальний адмін, інтервали тощо
// =====================

builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings"));

// MVC
builder.Services.AddControllersWithViews();

// =====================
// СЕСІЯ + UserSession
// =====================

builder.Services.AddHttpContextAccessor();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<IUserSession, UserSession>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

using System;
using System.IO;
using FlashCardMemory.Persistence.Data;
using FlashCardMemory.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =====================
// ПІДКЛЮЧЕННЯ ДО ІСНУЮЧОЇ БАЗИ WinForms
// =====================

// Папка Web-проєкту (FlashCardMemory.Web)
var contentRoot = builder.Environment.ContentRootPath;

// ..\FlashCardMemory.WinForms\bin\Debug\net8.0-windows\flashcards.db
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

// DbContext для роботи з існуючою базою
builder.Services.AddDbContext<FlashcardsDbContext>(options =>
    options.UseSqlite(connectionString));

// MVC (контролери + Razor Views)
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

// Наш сервіс для зберігання AppMode / CurrentUserId
builder.Services.AddScoped<IUserSession, UserSession>();

var app = builder.Build();

// НІЯКИХ EnsureCreated/Migrate – база вже існує у WinForms

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Обов'язково до UseAuthorization
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

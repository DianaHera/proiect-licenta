using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FoodWorld.Data;
using FoodWorld.Models;
using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("FoodWorldContextConnection")
    ?? throw new InvalidOperationException("Connection string 'FoodWorldContextConnection' not found.");

builder.Services.AddDbContext<FoodWorldContext>(options =>
    options.UseSqlServer(connectionString));

// Identity (ApplicationUser + Roles)
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<FoodWorldContext>();

// (de obicei e redundant, dar ajută în unele configurații)
builder.Services.AddAuthentication();

// Authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

// Services
builder.Services.AddScoped<FoodWorld.Service.AIService>();

// DinkToPdf
// IMPORTANT: funcționează doar dacă ai librăria nativă (ex: pachetul DinkToPdfIncludesDependencies) și rulezi x64.
builder.Services.AddSingleton<IConverter>(new SynchronizedConverter(new PdfTools()));

// Razor Pages + protejăm folderul /Admin cu o politică de autorizare
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
});

var app = builder.Build();

// SEED (rol Admin + user admin)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedData.InitializeAsync(services);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();

using DinkToPdf.Contracts;
using DinkToPdf;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PROIECT_Web.Data;
using DinkToPdf;
using DinkToPdf.Contracts;
using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("PROIECT_WebContextConnection") ?? throw new InvalidOperationException("Connection string 'PROIECT_WebContextConnection' not found.");

builder.Services.AddDbContext<PROIECT_WebContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("PROIECT_WebContextConnection")));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false).AddRoles<IdentityRole>().AddEntityFrameworkStores<PROIECT_WebContext>();

builder.Services.AddScoped<PROIECT_Web.Service.AIService>();


if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
}


// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();
// dupã `var app = builder.Build();`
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

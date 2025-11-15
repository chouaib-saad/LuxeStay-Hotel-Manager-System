using Microsoft.EntityFrameworkCore;
using HotelApp.Models;
using Microsoft.Extensions.FileProviders;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure DbContext
builder.Services.AddDbContext<hoteldbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("HotelDb"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("HotelDb"))
    ));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Serve static files from project's wwwroot (default)
app.UseStaticFiles();

// Also serve static files from the project folder 'img' (mapped to '/projimg') so images placed in HotelApp\img are accessible
var externalImgDir = Path.Combine(builder.Environment.ContentRootPath, "img");
if (Directory.Exists(externalImgDir))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(externalImgDir),
        RequestPath = "/projimg"
    });
}

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
using Microsoft.EntityFrameworkCore;
using StoreApp.Data.Abstract;
using StoreApp.Data.Concrete;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<StoreDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("StoreDbConnection"), b => b.MigrationsAssembly("StoreApp.Web"));
});
    
builder.Services.AddScoped<IStoreRepository, EFStoreRepository>();
var app = builder.Build();

app.UseStaticFiles();

// products/telefon => kategoriye göre filtreleme için route tanımlaması
app.MapControllerRoute("products_in_category", "product/{category?}", new { controller = "Home", action = "Index" });

// iphone-18 => ürün detay sayfası için route tanımlaması
app.MapControllerRoute("product-details", "{name}", new { controller = "Home", action = "Details"});

app.MapDefaultControllerRoute();

app.Run();

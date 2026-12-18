using Microsoft.AspNetCore.Mvc;
using StoreApp.Data.Abstract;
using StoreApp.Web.Models;

namespace StoreApp.Web.Controllers;

public class HomeController : Controller
{
    public int PageSize = 3;
    private readonly IStoreRepository _storeRepository;
    public HomeController(IStoreRepository storeRepository)
    {
        _storeRepository = storeRepository;
    }
    // GET: HomeController
    // category: adresteki {category?} bölümünden gelir (product/telefon => "telefon"), adreste yoksa null olur
    public IActionResult Index(string? category, int page = 1)
    {
        // Sorgu burada sadece tanımlanır, veritabanında ToList() ve Count() çağrılınca çalışır
        var query = _storeRepository.Products;

        // Kategori seçilmemişse filtre uygulanmaz, tüm ürünler listelenir
        if (!string.IsNullOrEmpty(category))
        {
            // Bir ürünün birden fazla kategorisi olabilir, en az birinin Url'i eşleşiyorsa ürün listeye alınır
            query = query.Where(p => p.Categories.Any(c => c.Url == category));
        }

        var products = query
        // Skip/Take her sayfada tutarlı sonuç versin diye sabit bir sıralama gerekir
        .OrderBy(p => p.Id)
        .Skip((page -1) * PageSize) // 1 - 1 => 0 * 3 => "0", 2 - 1 => 1 * 3 => "3", 3 - 1 => 2 * 3 => "6"
        .Take(PageSize)
        .Select(p => new ProductViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            // Ürünün kategori adlarını tek metinde birleştirir, örneğin "Telefon, Laptop"
            Category = string.Join(", ", p.Categories.Select(c => c.Name)),
            Price = p.Price
        })
        .ToList();
        return View(new ProductListViewModel 
        { 
            Products = products,
            PageInfo = new PageInfo
            {
                CurrentPage = page,
                // Filtrelenmiş ürün sayısı, sayfa sayısı seçili kategoriye göre hesaplanır
                TotalItems = query.Count(),
                ItemsPerPage = PageSize
            } 
        });
    }

}

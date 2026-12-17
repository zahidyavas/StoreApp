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
    public IActionResult Index(int page = 1)
    {
        var products = _storeRepository
        .Products
        .Skip((page -1) * PageSize) // 1 - 1 => 0 * 3 => "0", 2 - 1 => 1 * 3 => "3", 3 - 1 => 2 * 3 => "6"
        .Take(PageSize)
        .Select(p => new ProductViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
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
                TotalItems = _storeRepository.Products.Count(),
                ItemsPerPage = PageSize
            } 
        });
    }

}

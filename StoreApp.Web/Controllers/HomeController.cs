using Microsoft.AspNetCore.Mvc;

namespace StoreApp.Web.Controllers;

public class HomeController : Controller
{
    // GET: HomeController
    public IActionResult Index()
    {
        return View();
    }

}


using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // return View();
        return Redirect("~/scalar");
    }
}

using Microsoft.AspNetCore.Mvc;

namespace aparatura.webapp.Areas.Admin.Contoller;
[Area("admin")]
public class SocialController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}
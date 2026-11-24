using Microsoft.AspNetCore.Mvc;

namespace aparatura.webapp.Areas.Admin.Contoller;
[Area(nameof(Admin))]
public class ServicesController(IServicesManager servicesManager) : Controller
{
    // GET
    public async Task<IActionResult> Index(Pagination model)
    {
        var result = await servicesManager.GetAdminAll(model);
        return View(result);
    }
    public async Task<IActionResult> Detail(string id)
    {
        var result = await servicesManager.GetById(id);
        return View(result);
    }

    public IActionResult Create()
        => View();

    [HttpPost]
    public async Task<IActionResult> Create(CreateServicesDto model)
    {
        await servicesManager.Create(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(string id)
    {
        var result = await servicesManager.GetById(id);
        var vm = new UpdateServicesDto(result.Id.ToString(), result.IconUrl, result.Title, result.Description);
        return View(vm);
    }
}
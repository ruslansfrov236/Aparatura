using Microsoft.AspNetCore.Mvc;

namespace aparatura.webapp.Areas.Admin.Contoller;

[Area("admin")]
public class HeaderAnimasiyaController (IHeaderAnimasiyaManager headerAnimasiyaManager): Controller
{
    // GET
    public async Task<IActionResult> Index()
    {
        var result = await headerAnimasiyaManager.GetClientAll();
        return View(result);
    }

    public async Task<IActionResult> Detail(string id)
    {
        var result = await headerAnimasiyaManager.GetByIdAsync(id);
        return View(result);
    }

    public IActionResult Create()
        => View();

    [HttpPost]
    public async Task<IActionResult> Create(CreateHeaderAnimasiyaDto model)
    {
        await headerAnimasiyaManager.CreateAsync(model);
        return RedirectToAction(nameof(Index));
    }
   

    public async Task<IActionResult> Update(string id)
    {
        var result = await headerAnimasiyaManager.GetByIdAsync(id);
        var vm = new UpdateHeaderAnimasiyaDto(result.Id.ToString(), result.Title, result.Content);
        return View(vm);
    }
    [HttpPost]
    public async Task<IActionResult> Update(UpdateHeaderAnimasiyaDto model)
    {
        await headerAnimasiyaManager.UpdateAsync(model);
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> SoftDelete(string id)
    {
        await headerAnimasiyaManager.SoftDeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> RestoreDelete(string id)
    {
        await headerAnimasiyaManager.RestoreDeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
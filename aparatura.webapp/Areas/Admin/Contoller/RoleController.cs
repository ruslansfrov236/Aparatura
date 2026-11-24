using Microsoft.AspNetCore.Mvc;

namespace aparatura.webapp.Areas.Admin.Contoller;

[Area("admin")]
public class RoleController(IRoleManager _roleManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(Pagination model)
    {
        var result = await _roleManager.GetAllAsync(model);
        return View(result);
    }

    [HttpGet]
    public  IActionResult Create()
    {
        ViewBag.RoleModel  = Enum.GetValues<RoleModel>()
            .Select(x => new SelectListItem
            {
                Text = x.ToString(),
                Value = ((int)x).ToString()
            })
            .ToList();
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateRoleDto model)
    {
        await _roleManager.Create(model);
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public  async Task<IActionResult> Update(string id)
    {
        var result = await _roleManager.GetByIdAsync(id);
        ViewBag.RoleModel  = Enum.GetValues<RoleModel>()
            .Select(x => new SelectListItem
            {
                Text = x.ToString(),
                Value = ((int)x).ToString()
            })
            .ToList();

        var vm = new UpdateRoleDto(result.Id, result.Name, result.RoleModel);
        return View(vm);
    }
    [HttpPost]
    public async Task<IActionResult> Update(UpdateRoleDto model)
    {
        await _roleManager.Update(model);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        await _roleManager.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}
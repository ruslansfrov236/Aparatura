namespace aparatura.webapp.Areas.Admin.Contoller;
[Area("admin")]
public class DisplayValueController (IDisplayValueManager displayValueManager) : Controller
{
    // GET
    public async Task<IActionResult> Index(Pagination model)
    {
        var result = await displayValueManager.GetAdminAll(model);
        return View(result);
    }
    public async Task<IActionResult> Detail(string id)
    {
        var result = await displayValueManager.GetById(id);
        return View(result);
    }

    public IActionResult Create()
    {
        ViewBag.DisplayValueType  = Enum.GetValues<DisplayValueType>()
            .Select(x => new SelectListItem
            {
                Text = x.ToString(),
                Value = ((int)x).ToString()
            })
            .ToList();
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateDisplayValueDto model)
    {
        await displayValueManager.Create(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(string id)
    {
        var result = await displayValueManager.GetById(id);

        ViewBag.DisplayValueType  = Enum.GetValues<DisplayValueType>()
            .Select(x => new SelectListItem
            {
                Text = x.ToString(),
                Value = ((int)x).ToString()
            })
            .ToList();
        var vm = new UpdateDisplayValueDto(result.Id.ToString(), result.Title, result.Value, result.DisplayValueType);

        return View(vm);
    }
    
    [HttpPost]
    public async Task<IActionResult> Update(UpdateDisplayValueDto model)
    {
        await displayValueManager.Update(model);
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> SoftDelete(string id )
    {
        await displayValueManager.SoftDeleted(id);
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> RestoreDelete(string id )
    {
        await displayValueManager.RestoreDeleted(id);
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> Delete(string id )
    {
        await displayValueManager.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}
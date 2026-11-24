
namespace aparatura.webapp.Areas.Admin.Contoller;
[Area("admin")]
public class WhyChooseController(IWhyChooseManager chooseManager) : Controller
{
    
    [HttpGet]
    public async Task<IActionResult> Index(Pagination model)
    {
        var result = await chooseManager.GetAdminAll(model);
        return View(result);
    }
    
    [HttpGet]
    public async Task<IActionResult> Detail(string id)
    {
        var result = await chooseManager.GetById(id);
        return View(result);
    }

    [HttpGet]
    public IActionResult Create()
        => View();

    [HttpPost]
    public async Task<IActionResult> Create(CreateWhyChooseDto model)
    {
        await chooseManager.Create(model);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Update(string id)
    {
        var result =await chooseManager.GetById(id);
        var vm = new UpdateWhyChooseDto(result.Id.ToString(), result.Title, result.Content, result.Description, result.Voice);

        return View(vm);
    }
    
    [HttpPost]
    public async Task<IActionResult> Update(UpdateWhyChooseDto model)
    {
        await chooseManager.Update(model);
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> SoftDeleted(string id)
    {
        await chooseManager.SoftDeleted(id);
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> RestoreDelete(string id)
    {
        await chooseManager.RestoreDeleted(id);
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        await chooseManager.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}
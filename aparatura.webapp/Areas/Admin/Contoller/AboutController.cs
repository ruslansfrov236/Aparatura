

namespace aparatura.webapp.Areas.Admin.Contoller
{
    [Area("admin")]
    public class AboutController(IAboutManager aboutManager) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(Pagination model)
        {
            var results = await aboutManager.GetAdminAllAsync(model);
            return View(results);
        }
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            var results = await aboutManager.GetByIdAsync(id);
            return View(results);
        }
        [HttpGet]
        public IActionResult Create()
        => View();
        [HttpPost]
        public async Task<IActionResult> Create(CreateAboutDto model)
        {
            await aboutManager.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var results = await aboutManager.GetByIdAsync(id);

            var vm = new UpdateAboutDto(results.Id.ToString(), results.Title,results.Content ,results.Description, results.ImageUrl,
                results.UploadFile);
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateAboutDto model)
        {
            await aboutManager.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> SoftDelete(string id)
        {
            await aboutManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> RestoreDeleted(string id)
        {
            await aboutManager.RestoreDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await aboutManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

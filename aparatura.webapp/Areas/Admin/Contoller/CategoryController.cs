namespace aparatura.webapp.Areas.Admin.Contoller
{
    [Area("admin")]
    public class CategoryController(ICategoryManager categoryManager) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(Pagination model)
        {
            var categories = await categoryManager.GetAdminAll(model);
           return View(categories );
        }
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            var category = await categoryManager.GetById(id);
            return View(category);
        }


        [HttpGet]
        public IActionResult Create()
        => View();
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto model)
        {
            await categoryManager.Create(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var category = await categoryManager.GetById(id);

            var updateCategoryDto = new UpdateCategoryDto(id: category.Id.ToString(), name: category.Name, iconUrl: category.İconUrl, description:category.Description);
            return View(updateCategoryDto);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateCategoryDto model)
        {
            await categoryManager.Update(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> SoftDelete(string id)
        {
            await categoryManager.SoftDeleted(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> RestoreDeleted(string id)
        {
            await categoryManager.RestoreDeleted(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await categoryManager.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
namespace aparatura.webapp.Areas.Admin.Contoller
{
    [Area("admin")]
    public class SubCategoryController(ISubCategoryManager subCategoryManager, ICategoryManager categoryManager)
        : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(Pagination model)
        {
            var result = await subCategoryManager.GetAdminAll(model);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            var result = await subCategoryManager.GetById(id);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var category = await categoryManager.GetClientAll();
            ViewBag.Category = category;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSubCategoryDto model)
        {
            await subCategoryManager.Create(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var result = await subCategoryManager.GetById(id);
            var category = await categoryManager.GetClientAll();
            ViewBag.Category = category;

            var vm = new UpdateSubCategoryDto(result.Id.ToString(), result.Name,result.CategoryId);
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateSubCategoryDto model)
        {
            if (!ModelState.IsValid)
            {
                var category = await categoryManager.GetClientAll();
                ViewBag.Category = category;
                return View(model);
            }

            await subCategoryManager.Update(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> SoftDelete(string id)
        {
            await subCategoryManager.SoftDeleted(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> RestoreDeleted(string id)
        {
            await subCategoryManager.RestoreDeleted(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await subCategoryManager.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
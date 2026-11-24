using Microsoft.AspNetCore.Mvc;

namespace aparatura.webapp.Areas.Admin.Contoller
{
    [Area("admin")]
    public class BrandController(IBrandManager brandManager) : Controller
    {
        public async  Task<IActionResult> Index(Pagination model)
        {
            var results =await brandManager.GetAdminAllAsync(model);
            return View(results);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            var results = await brandManager.GetByIdAsync(id);
            return View(results);
        }
        [HttpGet]
        public IActionResult Create()
        => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateBrandDto model)
        {
            await brandManager.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var results = await brandManager.GetByIdAsync(id);
            var vm = new UpdateBrandDto()
            {
                Id = results.Id.ToString(), 
                Name=results.Name , 
                ImageUrl = results.ImageUrl,
                UploadFile=results.UploadFile
            };
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateBrandDto model)
        {
            await brandManager.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> SoftDelete(string id)
        {
            await brandManager.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> RestoreDeleted(string id)
        {
            await brandManager.RestoreDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await brandManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace aparatura.webapp.Areas.Admin.Contoller
{
    [Area("admin")]
    public class FeatureController (IFeatureManager featureManager, IHeaderManager headerManager): Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(Pagination model)
        {
            var results = await featureManager.GetAdminAllAsync(model);
            return View(results);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            var results = await featureManager.GetByIdAsync(id);
            return View(results);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {

           var header = await headerManager.GetAllAsync();
           ViewBag.Header = header.Select(a => new SelectListItem()
           {
               Text = a.Title,
               Value = a.Id.ToString()
           }).ToList();
           return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateFeatureDto model)
        {
            await featureManager.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var results = await featureManager.GetByIdAsync(id);
            var header = await headerManager.GetAllAsync();
            ViewBag.Header =  header.Select(a => new SelectListItem()
            {
                Text = a.Title,
                Value = a.Id.ToString()
            }).ToList();
            var vm = new UpdateFeatureDto(results.Id.ToString(), results.IconUrl, results.Title, results.HeaderId);
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateFeatureDto model)
        {
            await featureManager.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> SoftDelete(string id)
        {
            await featureManager.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> RestoreDeleted(string id)
        {
            await featureManager.RestoreDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await featureManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

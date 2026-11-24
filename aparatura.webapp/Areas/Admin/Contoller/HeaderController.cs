using aparatura.data;
using Microsoft.AspNetCore.Mvc;

namespace aparatura.webapp.Areas.Admin.Contoller
{
    [Area("admin")]
    public class HeaderController(IHeaderManager headerManager) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(Pagination model)
        {
            var results = await headerManager.GetAdminAllAsync(model); 
            return View(results);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            var result = await headerManager.GetEntityByIdAsync(id);
            return View(result);
        }
        [HttpGet]
        public IActionResult Create()
            => View();
        [HttpPost]
        public async Task<IActionResult> Create(CreateHeaderDto model)
        {
            await headerManager.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var result = await headerManager.GetEntityByIdAsync(id);

            ViewBag.Url = Configuration.AzureImageUrl;
            var vm = new UpdateHeaderDto()
            {
              Id= result.Id.ToString(), 
              Title = result.Title,
              Content = result.Content,
              Description = result.Description,
              ImageUrl = result.ImageUrl,
              BackgroundImageUrl = result.BackgroundImageUrl,
              UploadBackgroundImage = result.UploadBackgroundImage,
              UploadFile = result.UploadFile
             
              
              
            };
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateHeaderDto model)
        {
            await headerManager.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> SoftDelete(string id)
        {
            await headerManager.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> RestoreDeleted(string id)
        {
            await headerManager.RestoreDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await headerManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

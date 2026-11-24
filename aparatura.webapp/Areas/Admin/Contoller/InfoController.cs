using aparatura.business.Concrete.Manager;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace aparatura.webapp.Areas.Admin.Contoller
{
    [Area("admin")]
    public sealed class InfoController(IInfoManager infoManager) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(Pagination model)
        {
            var result =await  infoManager.GetAdminAllAsync(model);
            return View(result);
        }
        [HttpGet]
        public IActionResult Detail(string id)
        {
            var result = infoManager.GetByIdAsync(id);
            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
          
            ViewBag.InfoType  = Enum.GetValues<InfoType>()
                .Select(x => new SelectListItem
                {
                    Text = x.ToString(),
                    Value = ((int)x).ToString()
                })
                .ToList();
            return View();
        }
            
        [HttpPost]
        public async Task<IActionResult> Create(CreateInfoDto model)
        {
          
          await  infoManager.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            
            var result = await infoManager.GetByIdAsync(id);
            ViewBag.InfoType  = Enum.GetValues<InfoType>()
                .Select(x => new SelectListItem
                {
                    Text = x.ToString(),
                    Value = ((int)x).ToString()
                })
                .ToList();

            var vm = new UpdateInfoDto(result.Id.ToString(), result.Content, result.Title, result.Description, result.InfoType);
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateInfoDto model)
        {
            await infoManager.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> SoftDelete(string id)
        {
            await infoManager.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> RestoreDeleted(string id)
        {
            await infoManager.RestoreDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await infoManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

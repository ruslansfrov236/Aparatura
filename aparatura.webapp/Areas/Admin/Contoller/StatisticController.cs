using aparatura.business.Concrete.Manager;
using Microsoft.AspNetCore.Mvc;

namespace aparatura.webapp.Areas.Admin.Contoller
{
    [Area("admin")]
    public class StatisticController (IStaticticManager staticticManager , IAboutManager aboutManager) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(Pagination model)
        {
            var result = await staticticManager.GetAdminAll(model);
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            var result = await staticticManager.GetById(id);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var about = await aboutManager.GetClientList();
            ViewBag.About = about.Select(a=> new SelectListItem()
            {
                Text = a.Title,
                Value = a.Id.ToString()
            }).ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateStatisticDto model)
        {
            await staticticManager.Create(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
          var result =   await staticticManager.GetById(id);
          var about = await aboutManager.GetClientList();
          ViewBag.About = about.Select(a=> new SelectListItem()
          {
              Text = a.Title,
              Value = a.Id.ToString()
          }).ToList();
          var vm = new UpdateStatisticDto(result.Id.ToString(), result.Value, result.Title, result.AboutId);
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateStatisticDto model)
        {
            await staticticManager.Update(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> SoftDelete(string id) {
            await aboutManager.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> RestoreDelete(string id)
        {
            await aboutManager.RestoreDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id) {
            await aboutManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

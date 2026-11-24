using Microsoft.AspNetCore.Mvc;

namespace aparatura.webapp.Areas.Admin.Contoller
{
    [Area("admin")] 
    public class HeaderButtonController(IHeaderButtonManager headerButtonManager, IHeaderManager headerManager) : Controller
    {
        private readonly IHeaderButtonManager _headerButtonManager = headerButtonManager;

        [HttpGet]
        public async Task<IActionResult> Index(Pagination model)
        {
            var results =await _headerButtonManager.GetAdminAllAsync(model);   
            return View(results);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            var results = await _headerButtonManager.GetByIdAsync(id);
            return View(results);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var header = await headerManager.GetAllAsync();
            ViewBag.Header = header.Select(x => new SelectListItem
                {
                    Text = x.Title,
                    Value = x.Id.ToString()
                })
                .ToList();;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateHeaderButtonDto model)
        {
           
            await _headerButtonManager.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var results = await _headerButtonManager.GetByIdAsync(id);
            
            var header = await headerManager.GetAllAsync();
            ViewBag.Header = header.Select(x => new SelectListItem
                {
                    Text = x.Title,
                    Value = x.Id.ToString()
                })
                .ToList();;
            var vm = new UpdateHeaderButtonDto(results.Id.ToString() , results.Title, results.Url, results.HeaderId, results.IconUrl);
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateHeaderButtonDto model)
        {
            await _headerButtonManager.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> SoftDelete(string id)
        {
            await _headerButtonManager.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> RestoreDeleted(string id)
        {
            await _headerButtonManager.RestoreDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await _headerButtonManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

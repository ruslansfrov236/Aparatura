

namespace aparatura.webapp.Areas.Admin.Contoller
{
    [Area("admin")]
    public class LegalDocumentController(ILegalDocumentManager legalDocumentManager) : Controller
    {
        public async Task<IActionResult> Index(Pagination model)
        {
            var result =await legalDocumentManager.GetAdminAllAsync(model);
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult>  Detail(string id)
        {
            var result =await legalDocumentManager.GetByIdAsync(id);
            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.LegalDocument  = Enum.GetValues<LegalDocumentType>()
                .Select(x => new SelectListItem
                {
                    Text = x.ToString(),
                    Value = ((int)x).ToString()
                })
                .ToList();

            return View();
        }
            

        [HttpPost]
        public async Task<IActionResult> Create(CreateLegalDocumentDto model)
        {
            await legalDocumentManager.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            ViewBag.LegalDocument  = Enum.GetValues<LegalDocumentType>()
                .Select(x => new SelectListItem
                {
                    Text = x.ToString(),
                    Value = ((int)x).ToString()
                })
                .ToList();
            var result = await legalDocumentManager.GetByIdAsync(id);
            return View(result);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateLegalDocumentDto model)
        {
            await legalDocumentManager.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> SoftDelete(string id)
        {
            await legalDocumentManager.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> RestoreDeleted(string id)
        {
            await legalDocumentManager.RestoreDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await legalDocumentManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

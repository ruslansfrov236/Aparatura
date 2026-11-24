using Microsoft.AspNetCore.Mvc;

namespace aparatura.webapp.Areas.Admin.Contoller;

[Area("admin")]
public class ContactController(IContactManager contactManager) : Controller
{
    // GET
    public async Task<IActionResult> Index(Pagination model)
    {
        var result = await contactManager.GetAdminAll(model);
        return View(result);
    }

    public async Task<IActionResult> Details(string id)
    {
        var result = await contactManager.GetById(id);
        return View(result);
    }

    public IActionResult Create()
        => View();

    [HttpPost]
    public async Task<IActionResult> Create(CreateContactDto model)
    {
        await contactManager.Create(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(string id)
    {
        var result = await contactManager.GetById(id);

        var vm = new UpdateContactDto(result.id, result.WorkingHours,
            result.phone.Select(a=>a.Id.ToString()).ToList(),
            result.email.Select(a => a.Id.ToString()).ToList(),
            result.Adress,
            result.City,
            result.PostalCode,
            result.Latitude,
            result.Longitude,
            result.GoogleMapsUrl,
            result.country);

        return View(vm);
    }

    public async Task<IActionResult> Update(UpdateContactDto model)
    {
        await contactManager.Update(model);
        return RedirectToAction(nameof(Index));

    }

    public async Task<IActionResult> SoftDelete(string id)
    {
        await contactManager.SoftDeleted(id);
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Restore(string id)
    {
        await contactManager.RestoreDeleted(id);
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(string id)
    {
        await contactManager.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}
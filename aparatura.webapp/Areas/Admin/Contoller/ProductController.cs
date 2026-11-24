using Microsoft.AspNetCore.Mvc;

namespace aparatura.webapp.Areas.Admin.Contoller
{

    [Area("admin")]
    public class ProductController(IProductManager productManager , ICategoryManager  categoryManager, ISubCategoryManager subCategoryManager , IBrandManager brandManager) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(Pagination model)
        {
            var result =await productManager.GetAdminAll(model);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            var result = await productManager.GetById(id);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await  categoryManager.GetClientAll();
            var brands = await brandManager.GetClientAll();
            var subCategories = await subCategoryManager.GetClientAll();
            ViewBag.Categories = categories;
            ViewBag.Brands = brands;
            ViewBag.SubCategories = subCategories;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto model)
        {
            
            await productManager.Create(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var result = await productManager.GetById(id);
            var categories = await  categoryManager.GetClientAll();
            var brands = await brandManager.GetClientAll();
            var subCategories = await subCategoryManager.GetClientAll();
            ViewBag.Categories = categories;
            ViewBag.Brands = brands;
            ViewBag.SubCategories = subCategories;

            var vm = new UpdateProductDto()
            {
                Id = result.Id.ToString(),
                Name = result.Name,
                Description = result.Description,
                BrandsId = result.ProductBrands.Where(a => a.ProductId == result.Id).Select(a => a.BrandId).ToList(),
                CategoryId = result.CategoryId,
                Ceo = result.Ceo,
                Days = result.Days,
                Price = result.Price,
                ImageUrl = result.ImageUrl
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(string id, UpdateProductDto model)
        {
            await productManager.Update( model);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> SoftDelete(string id)
        {
            await productManager.SoftDeleted(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> RestoreDeleted(string id)
        {
            await productManager.RestoreDeleted(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await productManager.Delete(id);
            return RedirectToAction(nameof(Index));
        }   
    }
}

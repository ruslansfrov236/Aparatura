namespace aparatura.webapp.Areas.Admin.Contoller
{
    [Area("admin")]
    public class DashboardController(IUserManager userManager , IInfoManager infoManager,IProductManager productManager ) : Controller
    {
        public async Task<IActionResult> Index(Pagination model)
        {
            var productInfo = await infoManager.GetClientAll(InfoType.Admin);
            var userInfo = await infoManager.GetClientAll(InfoType.AdminUser);
            var productStatistic = await productManager.NewProductAsync();
            var users = await userManager.GetAllUsersAsync(model);
            var vm = new DashboardDto(productStatistic, productInfo, userInfo, users);
            return View(vm);
        }
    }
}

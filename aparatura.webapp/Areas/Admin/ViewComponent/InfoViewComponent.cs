namespace aparatura.webapp.Areas.Admin
{
    public class InfoViewComponent(IInfoManager infoManager, IHttpContextAccessor httpContextAccessor) : ViewComponent
    {
        public async Task<IViewComponentResult>InvokeAsync()
        {
            var path = httpContextAccessor?.HttpContext?.Request?.Path.Value.Trim('/')
       .ToLower();  
            

            InfoType infoType = path switch
            {

              
                "admin" => InfoType.Admin,
                "admin/about" => InfoType.AdminAbout,
                "admin/about/create" => InfoType.AdminAboutCreate,
                "admin/about/update" => InfoType.AdminAboutUpdate,
                "admin/brand" => InfoType.AdminBrand,
                "admin/brand/create" => InfoType.AdminBrandCreate,
                "admin/brand/update" => InfoType.AdminBrandUpdate,
                _ => throw new NotFoundException("Səhifə tapılmadı")
            };
            var info = await infoManager.GetClientAll(infoType);

            return View(info);
        }
    }
}
